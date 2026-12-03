using Autofac;
using HarmonyLib;
using KitsuneCommand.Configuration;
using KitsuneCommand.Data;
using KitsuneCommand.Data.Repositories;
using KitsuneCommand.Features;
using KitsuneCommand.Plugins;
using KitsuneCommand.Services;
using KitsuneCommand.Web;
using KitsuneCommand.Web.Auth;
using KitsuneCommand.WebSocket;

namespace KitsuneCommand.Core
{
    /// <summary>
    /// Orchestrates the mod's boot sequence and manages the full lifecycle.
    /// </summary>
    public class ModLifecycle
    {
        /// <summary>
        /// Static accessor to the DI container. Useful for classes 7D2D instantiates
        /// directly (e.g. ConsoleCmdAbstract subclasses) that can't receive
        /// constructor-injected dependencies the normal way.
        /// Null until <see cref="Initialize"/> has run.
        /// </summary>
        public static IContainer Container { get; private set; }

        private IContainer _container;
        private Harmony _harmony;
        private WebServerHost _webServer;
        private WebSocketHost _wsServer;
        private ModEventBus _eventBus;
        private ChatCommandFeature _chatCommandFeature;
        private IPlayerMetadataRepository _metadataRepo;

        public void Initialize()
        {
            // 1. Load configuration
            var settings = ConfigManager.LoadAppSettings(ModEntry.ModPath);
            Log.Out($"[KitsuneCommand] Configuration loaded. Web URL: {settings.WebUrl}");

            // 2. Initialize database and run migrations
            DatabaseBootstrap.Initialize(settings.DatabasePath, ModEntry.ModPath);
            Log.Out("[KitsuneCommand] Database initialized.");

            // 3. Build DI container
            _container = ServiceRegistry.Build(settings);
            Container = _container; // expose statically for ConsoleCmd classes
            Log.Out("[KitsuneCommand] Service container built.");

            // 4. Apply Harmony patches
            PatchByHarmony();

            // 5. Load plugins
            PluginManager.LoadPlugins(Path.Combine(ModEntry.ModPath, "Plugins"));
            Log.Out($"[KitsuneCommand] {PluginManager.LoadedPlugins.Count} plugin(s) loaded.");

            // 6. Register game event handlers
            _eventBus = _container.Resolve<ModEventBus>();
            RegisterModEventHandlers();
            Log.Out("[KitsuneCommand] Game event handlers registered.");

            // 7. Initialize token validator for WebSocket auth
            TokenValidator.Initialize("KitsuneCommand");

            // 8. Start web server (deferred until GameStartDone for most endpoints)
            _webServer = new WebServerHost(settings, _container);
            _webServer.Start();
            Log.Out($"[KitsuneCommand] Web server started on {settings.WebUrl}");

            // 8. Start WebSocket server
            _wsServer = new WebSocketHost(settings, _container);
            _wsServer.Start();
            Log.Out($"[KitsuneCommand] WebSocket server started on port {settings.WebSocketPort}");
        }

        private void PatchByHarmony()
        {
            try
            {
                _harmony = new Harmony("com.kitsunecommand.mod");
                _harmony.PatchAll(typeof(ModLifecycle).Assembly);
                Log.Out("[KitsuneCommand] Harmony patches applied.");

                // NOTE: KitsuneCommand no longer ships a paint-index widener.
                // The 255-paint network limit is now broken entirely by the
                // standalone KitsunePaintUnlocked mod (0_PaintUnlocked), which
                // owns the NetPackageSetBlockTexture Setup/write/read/ProcessPackage
                // patches. KC applying its own copy on top double-patched the
                // same methods — KC's stale 21-byte-encoding ReadPrefix threw
                // an NRE in the net deserializer and kicked any client who
                // painted. Removed entirely; KC is out of the paint-networking
                // business.
            }
            catch (Exception ex)
            {
                KLog.Error($"[KitsuneCommand] Failed to apply Harmony patches: {ex.Message}");
                KLog.Exception(ex);
            }
        }

        private void RegisterModEventHandlers()
        {
            // Game lifecycle events
            ModEvents.GameAwake.RegisterHandler(OnGameAwake);
            ModEvents.GameStartDone.RegisterHandler(OnGameStartDone);
            ModEvents.GameShutdown.RegisterHandler(OnGameShutdown);

            // Player events
            ModEvents.PlayerLogin.RegisterHandler(OnPlayerLogin);
            ModEvents.PlayerSpawnedInWorld.RegisterHandler(OnPlayerSpawnedInWorld);
            ModEvents.PlayerDisconnected.RegisterHandler(OnPlayerDisconnected);
            ModEvents.PlayerSpawning.RegisterHandler(OnPlayerSpawning);
            ModEvents.SavePlayerData.RegisterHandler(OnSavePlayerData);

            // World events
            ModEvents.EntityKilled.RegisterHandler(OnEntityKilled);
            ModEvents.ChatMessage.RegisterHandler(OnChatMessage);

            // Log callback
            Log.LogCallbacks += OnLogCallback;
        }

        // --- V2.5 API: All handlers use ref struct data params ---

        private void OnGameAwake(ref ModEvents.SGameAwakeData _data)
        {
            _eventBus.Publish(new GameAwakeEvent());
        }

        private void OnGameStartDone(ref ModEvents.SGameStartDoneData _data)
        {
            ModEntry.IsGameStartDone = true;
            Log.Out("[KitsuneCommand] Game start complete. All systems active.");

            // Each step runs on its own: one that throws (an overhaul's items, icons or
            // map data KC doesn't expect) used to abort the rest, and chat commands,
            // wired up last, then silently did nothing.

            // Initialize player tracking
            InitStep("player tracking", () => _container.Resolve<LivePlayerManager>().Initialize());

            // Initialize map tile renderer
            InitStep("map renderer", () => _container.Resolve<MapTileRenderer>().Initialize());

            // Initialize chat persistence
            InitStep("chat persistence", () => _container.Resolve<ChatPersistenceService>().Initialize());

            // Initialize feature modules
            InitStep("features", () => _container.Resolve<FeatureManager>().InitializeAll());

            // Start publishing the in-game clock (blood moon alert, vote, panel clock)
            InitStep("game clock", () => _container.Resolve<GameIntegration.SkyWatcher>().Initialize());

            // Initialize game item catalog (reads all ItemClass entries)
            InitStep("item catalog", () => _container.Resolve<GameItemCatalog>().Initialize());

            // Initialize item icon service (serves icon PNGs from Data/ItemIcons)
            InitStep("item icons", () => _container.Resolve<ItemIconService>().Initialize());

            // Initialize Steam/EOS registration tracker (subscribes to log events)
            InitStep("Steam/EOS tracker", () => _container.Resolve<SteamRegistrationTracker>().Initialize());

            // Initialize backup service (loads settings and starts scheduler if enabled)
            InitStep("backups", () => _container.Resolve<BackupService>().Initialize());

            // Resolve chat command feature for direct command dispatch
            InitStep("chat commands", () => _chatCommandFeature = _container.Resolve<ChatCommandFeature>());

            // Resolve player metadata repo for chat name colors
            InitStep("chat name colors", () => _metadataRepo = _container.Resolve<IPlayerMetadataRepository>());

            _eventBus.Publish(new GameStartDoneEvent());
        }

        private static void InitStep(string name, Action init)
        {
            try
            {
                init();
            }
            catch (Exception ex)
            {
                KLog.Error($"[KitsuneCommand] Startup step '{name}' failed; the rest of KC keeps running: {ex.Message}");
                KLog.Exception(ex);
            }
        }

        private void OnGameShutdown(ref ModEvents.SGameShutdownData _data)
        {
            Log.Out("[KitsuneCommand] Shutting down...");

            _eventBus.Publish(new GameShutdownEvent());

            // Shutdown services
            try { _container?.Resolve<LivePlayerManager>()?.Shutdown(); } catch { }
            try { _container?.Resolve<GameIntegration.SkyWatcher>()?.Shutdown(); } catch { }
            try { _container?.Resolve<BackupService>()?.Shutdown(); } catch { }

            _wsServer?.Stop();
            _webServer?.Stop();
            _harmony?.UnpatchSelf();
            _container?.Dispose();

            Log.Out("[KitsuneCommand] Shutdown complete.");
        }

        private ModEvents.EModEventResult OnPlayerLogin(ref ModEvents.SPlayerLoginData _data)
        {
            var ci = _data.ClientInfo;
            if (ci == null) return ModEvents.EModEventResult.Continue;

            _eventBus.Publish(new PlayerLoginEvent
            {
                PlayerId = ci.CrossplatformId?.CombinedString,
                PlayerName = ci.playerName,
                EntityId = ci.entityId,
                PlatformId = ci.PlatformId?.CombinedString,
                Ip = ci.ip
            });

            return ModEvents.EModEventResult.Continue;
        }

        private void OnPlayerSpawnedInWorld(ref ModEvents.SPlayerSpawnedInWorldData _data)
        {
            var ci = _data.ClientInfo;
            if (ci == null) return;

            _eventBus.Publish(new PlayerSpawnedEvent
            {
                PlayerId = ci.CrossplatformId?.CombinedString,
                PlayerName = ci.playerName,
                EntityId = ci.entityId,
                RespawnType = (Abstractions.Models.RespawnType)(int)_data.RespawnType,
                PositionX = _data.Position.x,
                PositionY = _data.Position.y,
                PositionZ = _data.Position.z
            });
        }

        private void OnPlayerDisconnected(ref ModEvents.SPlayerDisconnectedData _data)
        {
            var ci = _data.ClientInfo;
            if (ci == null) return;

            _eventBus.Publish(new PlayerDisconnectedEvent
            {
                PlayerId = ci.CrossplatformId?.CombinedString,
                PlayerName = ci.playerName,
                EntityId = ci.entityId
            });
        }

        private void OnPlayerSpawning(ref ModEvents.SPlayerSpawningData _data)
        {
            var ci = _data.ClientInfo;
            if (ci == null) return;

            _eventBus.Publish(new PlayerSpawningEvent
            {
                PlayerId = ci.CrossplatformId?.CombinedString,
                PlayerName = ci.playerName,
                EntityId = ci.entityId
            });
        }

        private void OnSavePlayerData(ref ModEvents.SSavePlayerDataData _data)
        {
            var ci = _data.ClientInfo;
            if (ci == null) return;

            _eventBus.Publish(new SavePlayerDataEvent
            {
                PlayerId = ci.CrossplatformId?.CombinedString,
                PlayerName = ci.playerName,
                EntityId = ci.entityId
            });
        }

        private void OnEntityKilled(ref ModEvents.SEntityKilledData _data)
        {
            // Note: game API has a typo - "KilledEntitiy" not "KilledEntity"
            var killed = _data.KilledEntitiy;
            var killer = _data.KillingEntity;

            _eventBus.Publish(new EntityKilledEvent
            {
                DeadEntityId = killed?.entityId ?? -1,
                DeadEntityName = (killed as EntityAlive)?.EntityName ?? killed?.ToString(),
                KillerEntityId = killer?.entityId ?? -1,
                KillerName = (killer as EntityAlive)?.EntityName ?? killer?.ToString(),
                DeadEntityType = killed?.entityType.ToString()
            });
        }

        private ModEvents.EModEventResult OnChatMessage(ref ModEvents.SChatMessageData _data)
        {
            var message = _data.Message;
            var playerId = _data.ClientInfo?.CrossplatformId?.CombinedString;
            var entityId = _data.SenderEntityId;
            var senderName = _data.MainName;

            // Apply name color from player metadata if configured
            if (!string.IsNullOrEmpty(playerId) && _metadataRepo != null)
            {
                try
                {
                    var metadata = _metadataRepo.GetByPlayerId(playerId);
                    if (metadata?.NameColor != null)
                    {
                        senderName = $"[{metadata.NameColor}]{_data.MainName}[-]";
                    }
                }
                catch (Exception ex)
                {
                    Log.Warning($"[KitsuneCommand] Failed to apply name color: {ex.Message}");
                }
            }

            // Check if this is a chat command before publishing
            var isCommand = _chatCommandFeature != null
                            && _chatCommandFeature.IsRunning
                            && _chatCommandFeature.Settings.Enabled
                            && !string.IsNullOrEmpty(message)
                            && !string.IsNullOrEmpty(playerId)
                            && entityId > 0
                            && message.StartsWith(_chatCommandFeature.Settings.Prefix);

            // Always publish the chat event (for chat log / WebSocket broadcast)
            // senderName may include color codes from player metadata
            _eventBus.Publish(new ChatMessageEvent
            {
                PlayerId = playerId,
                EntityId = entityId,
                SenderName = senderName,
                ChatType = (ChatType)(int)_data.ChatType,
                Message = message
            });

            // If it's a command, dispatch it
            if (isCommand)
            {
                try
                {
                    _chatCommandFeature.HandleCommand(playerId, entityId, _data.MainName, message);
                }
                catch (Exception ex)
                {
                    Log.Warning($"[KitsuneCommand] Chat command error: {ex.Message}");
                }
            }

            return ModEvents.EModEventResult.Continue;
        }

        private void OnLogCallback(string message, string trace, UnityEngine.LogType logType)
        {
            _eventBus.Publish(new LogCallbackEvent
            {
                Message = message,
                LogLevel = logType.ToString()
            });
        }
    }
}
