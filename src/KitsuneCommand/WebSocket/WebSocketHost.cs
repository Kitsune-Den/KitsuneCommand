using Autofac;
using KitsuneCommand.Configuration;
using WebSocketSharp.Server;

namespace KitsuneCommand.WebSocket
{
    /// <summary>
    /// Manages the WebSocketSharp server lifecycle.
    /// </summary>
    public class WebSocketHost
    {
        private readonly AppSettings _settings;
        private readonly IContainer _container;
        private WebSocketServer _server;

        public WebSocketHost(AppSettings settings, IContainer container)
        {
            _settings = settings;
            _container = container;
        }

        public void Start()
        {
            try
            {
                _server = new WebSocketServer(_settings.WebSocketPort);
                _server.KeepClean = false; // Don't auto-close idle connections
                _server.WaitTime = TimeSpan.FromSeconds(30);
                // Endpoint path is "/kctunnel" because Cloudflare's managed WAF
                // blocks several path name classes with HTTP 400 at the edge, and
                // each rule took a deploy to discover:
                //   - /ws*         (blocks the WebSocket Upgrade handshake)
                //   - /socket*     (blocks ANY request incl. plain GET; /socket,
                //                   /sockets, /socketio, /socket.io all covered)
                //   - /*events*    (also blocks plain GET; caught us via /kcevents
                //                   which looked KC-specific but still matched)
                // /kctunnel is empirically clean across every probe we've thrown
                // at it. Prefer KC-prefixed names like this one so a future
                // generic-name rule doesn't bite again.
                _server.AddWebSocketService<TelnetBehavior>("/kctunnel");
                _server.Start();

                // Initialize the broadcaster
                var eventBus = _container.Resolve<Core.ModEventBus>();
                EventBroadcaster.Initialize(_server, eventBus);

                Log.Out($"[KitsuneCommand] WebSocket server listening on port {_settings.WebSocketPort}");
            }
            catch (Exception ex)
            {
                KLog.Error($"[KitsuneCommand] Failed to start WebSocket server: {ex.Message}");
                KLog.Exception(ex);
            }
        }

        public void Stop()
        {
            try
            {
                _server?.Stop();
                _server = null;
                Log.Out("[KitsuneCommand] WebSocket server stopped.");
            }
            catch (Exception ex)
            {
                Log.Warning($"[KitsuneCommand] Error stopping WebSocket server: {ex.Message}");
            }
        }
    }
}
