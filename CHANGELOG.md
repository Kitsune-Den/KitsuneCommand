# Changelog

All notable changes to KitsuneCommand are documented here. The format is based
on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project
adheres to a semver-ish versioning convention documented in
[`docs/RELEASES.md`](docs/RELEASES.md).

For richer release prose (screenshots, migration notes, troubleshooting), see
the matching [GitHub release](https://github.com/Kitsune-Den/KitsuneCommand/releases).
This file is the single source of truth that the (future) release workflow
pulls notes from — it's the minimum, the GitHub release page is the maximum.

## [Unreleased]

## [2.14.3] - 2026-12-03

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.14.3)
> · Runs on game version V3.5. V3.5 removed the one-argument `Log.Error` and
> `Log.Exception`, so on a V3.5 server KitsuneCommand threw "Method not found"
> the moment anything logged an error, and the server could fail to finish
> starting. Error logging now goes through Unity's own logger and the lines
> land in the server log exactly as they did before. One build still covers
> V3.2, V3.4 and V3.5, so there is a single download and nothing changes on
> the game versions KitsuneCommand already supported. No schema or config
> changes; minimum 7D2D version unchanged.

### Fixed

- **KitsuneCommand runs on game version V3.5.** V3.5 removed the one-argument
  `Log.Error` and `Log.Exception` that the mod used, so on a V3.5 server it
  threw "Method not found: void .Log.Error(string)" as soon as it reached any
  code that logged an error, and the server could fail to finish starting.
  Error logging now goes through Unity's own logger, which reaches the game's
  log by the same route as before, so the lines still appear as ERR and EXC
  exactly as they always did. One build covers V3.2, V3.4 and V3.5, so there
  is still a single download, and nothing behaves differently on the game
  versions KitsuneCommand already supported.

## [2.14.2] - 2026-11-25

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.14.2)
> · Blood moon fixes. The Discord blood moon alert, the `/skipbm` vote and
> the dashboard's live game time were all waiting for an in-game clock that
> nothing reported. They work now, and they use the blood moon day the game
> actually picked. "Allow Teleport During Blood Moon" and "Teleport Delay"
> were saved but ignored, and both now apply to `/home` and `/tp`. Teleport
> Delay defaults to 5 seconds, so if you never changed it, those commands
> now count down for 5 seconds before moving the player: set it to 0 to
> keep them instant. Discord `/time` shows the in-game day, time and next
> blood moon. No schema or config changes; minimum 7D2D version unchanged.

### Fixed

- **The Discord blood moon alert, the blood moon vote and the dashboard's
  live game time work.** All three wait for KitsuneCommand to report the
  in-game time, and nothing ever did. The "Blood Moon Rising!" alert never
  posted, `/skipbm` always said no vote was open, and the dashboard's game
  time and blood moon card only moved when the page was reloaded. KC now
  checks the game clock every couple of seconds and reports each new in-game
  minute. The blood moon counts as running from dusk on its day until dawn
  the next morning, the same as the game.
- **The blood moon vote and the dashboard's blood moon countdown use the day
  the game has picked.** The dashboard guessed it by rounding the current day
  up to a multiple of `BloodMoonFrequency`, and the vote did the same while
  mistaking the game's next blood moon day for the frequency. Both now read
  the day the game chose, so a `BloodMoonRange` that adds random days moves
  them too, and they show nothing when blood moons are off. The vote opens
  the set number of hours before dusk, which follows `DayLightLength` instead
  of always being 22:00, and the settings hints in every language now say
  dusk. With "Allow Vote During Blood Moon" off, voting now closes at dusk. A
  vote that passes after midnight skips to that morning rather than a day
  further on. `/api/server/info` gains `bloodMoonDay` and `isBloodMoon`, and
  plugins get `BloodMoonDay`, `DuskHour` and `DawnHour` on `SkyChangedEvent`.
- **"Allow Teleport During Blood Moon" now does something.** The setting
  (Settings > Blood Moon Restrictions) was saved but never checked, so
  players could still `/home` and `/tp` to a city in the middle of a horde
  after an admin turned it off. With it off, both commands are refused from
  dusk on the blood moon day until dawn the next morning, the same window
  the game uses, and the player is told when they can try again. A refused
  teleport doesn't start the cooldown or charge the city's points. Admin and
  moderator teleports from the panel still work.
- **The Teleport delay now counts down.** "Teleport Delay (seconds)" was
  saved but `/home` and `/tp` still moved players instantly. Now the player
  is told the teleport is coming and moves when the countdown runs out. It's
  cancelled, with a message saying why, if they walk more than 2 blocks away,
  lose any health, or die, and it's replaced if they ask for another `/home`
  or `/tp` (typing the same one again just restarts it). Disconnecting drops
  it. The blood moon setting and the city's points are checked again when
  the countdown ends, and the points and the cooldown are only taken once
  the player has actually moved, so a cancelled teleport costs nothing (a
  `/tp` to a city whose saved position can't be read no longer takes the
  points before refusing, either). 0 is still instant. Teleports from the
  panel are always instant.
- **The dashboard's blood moon Force Skip and vote status no longer race the
  chat vote.** Force Skip reset the vote from the web server's thread while
  `/skipbm` votes changed it on the game's main thread, so a vote cast at the
  same moment could corrupt the list of voters. The skip now runs on the main
  thread. If the game doesn't get to it within five seconds, nothing is
  skipped and the dashboard says the skip failed instead of reporting
  success. The vote status the dashboard polls read the voter list while
  votes were changing it, so it could fail or show a vote count that didn't
  match its voters. It now reads a copy the main thread saves after each
  change.
- **Discord `/time` shows the in-game time.** It was a placeholder that only
  said "Use /status for server details", and `/status` doesn't show the time
  either. It now gives the current day and time and when the next blood moon
  is: tonight, tomorrow, how many days away, or happening now (the card turns
  red while it runs). The blood moon day comes from the game itself, so it
  stays right when `BloodMoonRange` adds random days. If the world hasn't
  loaded yet, the command says so instead of failing.

## [2.14.1] - 2026-11-16

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.14.1)
> · `/home` works again. It was telling players they'd been teleported
> without moving them, because saved positions carry a decimal point and the
> game's teleport command refuses those. `/tp` and the panel's teleports had
> the same flaw. Existing homes work without being re-set. No schema or
> config changes; minimum 7D2D version unchanged.

### Fixed

- **`/home` and `/tp` actually teleport.** The game's `teleportplayer`
  command only accepts whole-number coordinates and quietly refuses anything
  with a decimal point. `/sethome` saves positions with one decimal place, so
  `/home` replied "Teleported to home" while the player stayed put. `/tp` to
  a city saved with decimals, and the panel's home and city teleports, failed
  the same way. Coordinates are now sent as whole numbers, landing the player
  on the saved block and on top of the surface. Homes that are already saved
  work as they are; nobody needs to `/sethome` again.

## [2.14.0] - 2026-11-10

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.14.0)
> · Safe zones: draw a rectangle on the Map page and zombies that wander in
> are despawned within a couple of seconds, with per-zone options for
> animals and the blood moon horde. Admins and moderators also get a land
> claims layer on the map. Steam-listed admins in `serveradmin.xml` are now
> recognized as admins (no more suspicion-log lines for them), and level
> changes in the player dialog actually stick. No schema changes; minimum
> 7D2D version unchanged.

### Added

- **Safe zones.** Admins can draw rectangles on the Map page (click two
  corners) where zombies can't stay. Every couple of seconds, any living
  enemy inside an enabled zone is despawned the way the game despawns
  zombies it no longer needs: no loot, no kill credit. That covers
  wanderers, screamer hordes and POI sleepers. Each zone can also remove
  passive animals, and can let the blood moon horde in on horde night.
  Zones show on the map for everyone. Only admins can draw, edit, pause or
  delete them, and each zone counts what it has removed since the server
  started. Stored as the `SafeZones` setting, so no schema change.
- **Land claims on the map.** A new map layer draws every placed land claim
  block with the area it protects (from the server's `LandClaimSize`),
  coloured per owner, with the owner's name on hover. Offline players'
  claims are included. Only admins and moderators see it, since on a PvP
  server it shows where the bases are.

### Fixed

- **Admins listed by Steam ID are recognized as admins.** KC looked up a
  player's permission level by their EOS ID only, so anyone listed in
  `serveradmin.xml` under `platform="Steam"` (or through a Steam group) read as
  a normal player. The suspicion log flagged them, and the Players page showed
  them as non-admins.
- **Changing a level in the player dialog now takes effect for Steam-listed
  admins.** The dialog wrote only to the player's EOS entry, and the lowest entry
  wins, so a Steam entry kept them at their old level while the panel reported
  success. Saving now leaves the player one entry at the chosen level (under
  their EOS ID when they have one), and removing a level clears both. If a Steam
  group still holds them at a lower level, the dialog says so. Saving other edits
  no longer rewrites the player's level.
- **Admin level changes apply while the player is online.** KC read the level
  once at spawn, so a level changed in game or in `serveradmin.xml` didn't count
  until the player reconnected, and a demoted admin stayed exempt from the
  suspicion log. It's now refreshed every 3 seconds.

## [2.13.1] - 2026-11-04

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.13.1)
> · The Store settings now do something. Purchase Cooldown, Max Daily
> Purchases and Price Multiplier were saved but never checked; `/buy`, `/shop`
> and the panel's Buy for Player now apply them. If you set any of these
> before and forgot, players will notice. No schema or config changes;
> minimum 7D2D version unchanged.

### Fixed

- **Store settings now apply to purchases.** The Purchase Cooldown, Max
  Daily Purchases and Price Multiplier under Store → Settings were saved but
  never checked. Now both in-game `/buy` and the panel's Buy for Player
  respect them. The multiplier changes what players are charged and what
  `/shop` lists (rounded to the nearest point). The cooldown and daily cap
  apply per player and are read from purchase history, so a restart doesn't
  reset them. The daily cap resets at 00:00 UTC, the same as `/signin`.
  Buy for Player counts too, because it spends the player's points. A refused
  purchase says how long to wait and is checked before anything drops, so it
  costs nothing. The buy dialog in the panel shows the price after the
  multiplier; the goods list still shows base prices.

## [2.13.0] - 2026-11-02

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.13.0)
> · Panel users can sign in through Steam once an admin turns it on, and a new
> admin-only Suspicion log records server-side signs of cheating (admin items,
> impossible movement, levelling and kill rates) for review, without acting on
> anyone. The Trader Zone Toggle (`ktrader`) is gone; on 3.x, use the world's
> `TraderProtection` sandbox option instead. Two migrations run on startup and
> only add (`013_steam_login`, `014_suspicion_log`); minimum 7D2D version
> unchanged.

### Added

- **Sign in through Steam (opt-in).** Panel users can link their Steam
  account under Settings → Account and then sign in with Steam instead of
  their password. It's off until an admin turns it on under Settings → Users
  and saves the panel's public address, which is pre-filled from the page
  they're on. Steam is told to send people back to that saved address, not
  to whatever the request's Host header claims, so a forged Host can't
  redirect someone's sign-in to another site. A Steam sign-in never creates
  an account or hands out a role. It only signs you in to the account
  you linked, and passwords (and `kcresetpw`) keep working. Admins can see
  who has Steam linked and remove a link from the Users table. Steam's
  answer is checked with Steam itself before it's trusted. The round trip
  is tied to the browser that started it, and the result comes back as a
  two-minute, single-use code, so the session token never appears in a
  URL. Needs outbound HTTPS to steamcommunity.com. In all 8 languages.
  Migration `013_steam_login.sql` adds a nullable `steam_id` column to
  `user_accounts`. It runs automatically on startup.

- **Suspicion log.** A new admin-only page records server-side signs of
  cheating for review: things a modified client can't hide from the server.
  It only records. Nothing on it kicks, bans or touches a player. Four
  detectors, each with its own on/off switch and thresholds under the page's
  Detectors tab:
  - *Inventory*, scanned every minute: admin and test items (`CreativeMode`
    Dev/Test), quality over the game's cap, stacks over the stack limit
    (3.3's stack multiplier included), and one item's count jumping between
    scans. Items the creative menu merely hides (`None`) are off by default,
    because vanilla hides hundreds of lootable items that way (schematics,
    quest notes, trophies) and modded items that extend them inherit it. An
    allow-list (with `prefix*`) covers the rest, seeded with the three Dev
    blocks players can pick up in POIs.
  - *Movement*, from the existing 3-second position sweep: sustained on-foot
    speed, single-sample jumps, and hanging well above the highest block
    without falling. Vehicles are excluded, and so are spawns, respawns,
    KC's home/city/admin teleports, and console `teleportplayer`/`tele`.
  - *Progression*: levels gained too fast, and unspent skill points that the
    levels gained don't explain, checked on each sweep and whenever the
    client saves player data.
  - *Kill rate*: zombie kills per minute over a ceiling (60 by default), high
    severity at twice the ceiling.

  Entries can be filtered by player, detector, severity and status, opened
  for details, and marked reviewed with a note. Optional Discord alerts go
  through the existing webhook service, at most one per player per detector
  every 30 minutes, from medium severity up by default. Admins (permission
  level 0) and listed player IDs are skipped; entries are kept for 90 days.
  In all 8 languages. Migration `014_suspicion_log.sql` adds the
  `suspicion_events` table.

- **Plugin API: `PlayerTeleportedEvent` and `EntityKilledEvent.DeadEntityType`.**
  Publish `PlayerTeleportedEvent` before moving a player from a plugin and the
  suspicion log won't record the move. `DeadEntityType` is the dead entity's
  type name (`Zombie`, `Animal`, `Player`, ...).

### Removed

- **Trader Zone Toggle (`ktrader`) and the KitsuneTraderUnlock client mod.**
  7D2D 3.x covers this with the world's own `TraderProtection` sandbox
  option (Default, Claimable or NotClaimable). The game's own trader-area
  checks read it, so you set it in the Sandbox editor instead
  of toggling it at runtime. Gone with it: the `ktrader` console command,
  the `/api/trader/*` endpoints, the Harmony patches on the trader-area
  checks, and the `KitsuneTraderUnlock` project. Two things to know:
  KC no longer rejects trader-area block changes on the server, so trader
  compounds rely on the game's client-side check alone, as in vanilla.
  And V2.5 has no `TraderProtection` option, so V2.5 servers lose the
  ability to unlock trader areas for cleanup. The old `TraderProtection`
  row in the settings table is left alone and is now unused.

## [2.12.1] - 2026-11-02

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.12.1)
> · Shop buys, CD keys and VIP gifts work without TFP_CommandExtensions. KC
> handed items out through that mod's `give` command and never checked the
> answer, so on servers without it players were charged and got nothing. KC
> now drops the items itself, and charges only once they're on the ground.
> No schema or config changes; minimum 7D2D version unchanged.

### Fixed

- **Shop buys, CD keys and VIP gifts took points but delivered nothing on
  some servers.** KC handed out items by running the `give` console command,
  which comes from the TFP_CommandExtensions mod, not the game, and it never
  checked what `give` printed. On a server without that mod, or with a copy
  built for a different game version, every delivery failed while points were
  taken and the panel said "Successfully purchased". KC now drops the items at
  the player's feet itself. Points are taken, keys counted as redeemed and
  gifts marked claimed only after the items are on the ground; if a drop fails
  the panel or chat says why and nothing is charged. Deliveries also stay on
  the ground for 10 minutes instead of the game's 60 seconds, and the player
  gets a whisper telling them where to look. Commands attached to a store item
  still run through the console as before.

## [2.12.0] - 2026-11-02

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.12.0)
> · The map is a real map now. Until this release it showed little more than
> flat biome colors, with players placed off its edge, because KC took the
> world's size from a file the game writes at a fraction of it. Tiles now
> show the terrain's shape, rivers and lakes, highways and dirt roads, and
> every town and POI, which you can hover to name. No schema or config
> changes; minimum 7D2D version unchanged.

### Fixed

- **The map showed only flat biome colors, and players weren't on it.** KC
  took the world's size from `biomes.png`, but the game writes that file
  smaller than the world: 1/8 on generated worlds, 1/2 on Navezgane. So player
  markers landed far off the map, zoom stopped early and blurry, and on
  generated worlds the heightmap was rejected for the wrong size. On Navezgane
  it was also read upside down. KC now reads the size from `map_info.xml`.
  Markers, coordinates and zoom match the world, and the heightmap is read the
  way the game writes it (south to north).
- **Player names in map popups are escaped.** A name containing HTML was
  inserted into the page as-is.

### Added

- **A real map.** Tiles now show hill shading, rivers and lakes, highways,
  country roads, and town and POI footprints, all from the world's own files.
  Hover a footprint to see the POI's name. A layer switch hides players or
  POIs. Big worlds are read a row at a time, so a 10k world doesn't need
  hundreds of MB to load, and the tile cache stops growing at 64 MB.

## [2.11.1] - 2026-10-26

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.11.1)
> · Bug fixes for 3.3+ servers and for overhaul installs. The dashboard has
> been calling every 3.3+ server "Hidden" whatever its visibility, and
> logging `GetInt: InvalidCastException ServerEnabled` on each refresh. KC
> now looks game settings up by name, so a game update that reorders them
> can't mix them up again, and the compatibility check catches this kind of
> shift before a release. On servers without TFP_CommandExtensions (Undead
> Legacy, for one), chat commands now answer again. Shop buys, CD keys and
> VIP gifts no longer take points or report success for an item the game
> doesn't have. No schema changes, nothing to migrate, still V2.5 through V3.4.

### Fixed

- **Dashboard showed every 3.3+ server as "Hidden", and logged
  `GetInt: InvalidCastException ServerEnabled` on each refresh.** KC compiles
  against V2.5, and C# bakes enum members in as numbers: `ServerVisibility`
  is #168 there. 3.3 added members to `EnumGamePrefs` ahead of it, so #168
  became `ServerEnabled` (a true/false pref). Reading it as a number failed,
  the dashboard got 0 and showed "Hidden" whatever the server's real
  visibility. KC now looks every game pref and stat up by name against the
  running game, so later shifts can't do this again.
- **Chat-command replies, ticket answers and delivery notices went nowhere on
  servers without TFP_CommandExtensions.** KC sent them with `pm`, which isn't
  a game command: it comes from the TFP_CommandExtensions mod in the server's
  `Mods/` folder. Overhaul installs (Undead Legacy, for one) can leave it out,
  and then `/shop`, `/sethome` and the rest looked like they did nothing. KC
  now sends the whisper itself through game API that's the same from V2.5 to V3.4.
- **Shop purchases took points and said "success" when the item didn't exist.**
  `give` answers "Item not found." for a name the game doesn't have, and KC
  ignored that. Store buys, `/buy`, CD keys and VIP gift claims now check every
  item name first and refuse, naming the bad ones, before charging or marking
  anything claimed. `/buy` now also tells the player the items were dropped at
  their feet, since `give` puts them on the ground, not in the bag.
- **One failing startup step switched off chat commands.** Startup ran its
  steps in a row and wired up chat commands last, so an exception anywhere
  earlier (item catalog, icons, map, backups) left them silently dead. Each
  step now runs on its own and logs its own error.

### Added

- `tools/GameCompatCheck` now catches shifted enum members. It compares every
  game enum the mods reference against the V2.5 reference assemblies and lists
  the shifted members the source uses. It found exactly this bug on 3.3 and
  3.4, and nothing else.

## [2.11.0] - 2026-10-26

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.11.0)
> · 7 Days to Die 3.4 support and a security fix. KC runs on 3.4 as is,
> and one build still covers V2.5 through V3.4. SkiaSharp moves to 2.88.9
> for the libwebp heap overflow (CVE-2023-4863), which the map renderer and
> item icons could reach through a crafted image in a mod. The web panel's
> ports can finally be changed: `WebPanelPort` works and API calls follow
> `WebUrl`, so two servers on one host can both run KC. Live updates also
> connect behind a reverse proxy on a non-standard port, and the map and
> item icons work when KC is installed in the user-data `Mods` folder. No
> schema changes, nothing to migrate, and existing installs keep ports
> 8888/8889/8890.

### Changed

- **Checked against 7 Days to Die 3.4 (V 3.4.0 b6, experimental).** No code
  changes were needed: the same build still runs on V2.5 through V3.4.
  Every game reference in all five mod DLLs resolves on 3.4, and all 23
  Harmony patches still bind, parameter names included. The members KC
  reads by reflection (`GameCompat`, the Sandbox table,
  `NetPackageSetBlock.blockChanges`) are all present. The Sandbox-governed
  serverconfig keys and the serverconfig.xml template are unchanged from 3.3.
  Booted on a local 3.4 dedicated server, KC loads, migrates, starts every
  feature and serves the panel. The Sandbox editor reads all 165 options,
  8 categories and 17 presets, and the item catalog loads with localized
  names. Not covered: anything that needs a connected player (inventory,
  Give Item, chat commands).

### Security

- **SkiaSharp 2.80.4 → 2.88.9** for CVE-2023-4863
  ([GHSA-j7hp-h8jx-5ppr](https://github.com/advisories/GHSA-j7hp-h8jx-5ppr)),
  the libwebp heap overflow. SkiaSharp fixed it in 2.88.6. KC decodes images
  from the game folder and installed mods (map tiles, item icons), and
  SkiaSharp sniffs the format itself, so a mod shipping a crafted WebP could
  reach it. The committed Windows and Linux `libSkiaSharp` natives are
  refreshed to match. The Linux library needs the same glibc (2.17+) and
  system libraries as before, so nothing changes on the host.

### Fixed

- **Map and item icons work when KC is in the user-data `Mods` folder.**
  7D2D also loads mods from the user-data folder (for example
  `%APPDATA%\7DaysToDie\Mods`), but KC assumed the game was two folders
  above its own. Installed there, the map said the world wasn't found and
  item icons were missing. The config editor's world list only showed
  Navezgane, and the editor and server-update feature looked for
  `serverconfig.xml` and `kitsune-update.conf` in the wrong place. KC now asks
  the game for its install folder. Installs in the game's own `Mods` folder
  behave exactly as before.
- **`tools/build.sh` ships every native library.** It only shipped
  `libSkiaSharp.so`, pulled from the NuGet cache, and only warned when it
  couldn't find it. A mod folder built with it and installed on Windows had
  no `libSkiaSharp.dll`, so the map renderer crashed. It now ships the same
  committed `x64/` natives as `build.ps1` (`libSkiaSharp.dll`,
  `libSkiaSharp.so`, `sqlite3.dll`) and fails the build if one is missing.
  The release workflow also opens the finished zip and refuses to publish
  unless `x64/` holds exactly those three.
- **The web panel's ports can actually be changed.** The frontend/login
  listener always bound 8890 and always forwarded API calls to 8888, no
  matter what `WebUrl` said. Moving the API port broke every panel request,
  and two servers on one host couldn't both run KC. The README documented a
  `WebPanelPort` setting that didn't exist; it does now (default 8890). The
  listener forwards to whatever port `WebUrl` names and tells the page which
  WebSocket port to use. Existing installs keep 8888/8889/8890; nothing to
  change unless you want different ports.
- **Live updates behind a reverse proxy on a non-standard port.** The
  panel's WebSocket dropped the page's port (`https://host:8443` connected
  to `wss://host/...`), so live chat, logs and player updates never
  arrived. It now stays on the page's own origin.

### Added

- `tools/GameCompatCheck` now checks Harmony patches too. It resolves each
  `[HarmonyPatch]` target the way `PatchAll` does and flags a missing
  method, an ambiguous overload, or a Prefix/Postfix parameter that no
  longer matches the target's (Harmony injects by name, so a renamed game
  parameter breaks a patch without a compile error).

## [2.10.1] - 2026-10-17

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.10.1)
> · A docs patch. The lockout-recovery guide now sends you to the right
> folder, and the release process behind it is tighter: one script bumps
> every version file and CI refuses a tag that doesn't match. The mod
> itself behaves exactly like 2.10.0, so there's no need to rush the
> upgrade. No schema changes, nothing to migrate, still V2.5 through V3.3.

### Fixed

- **Lockout recovery docs point at the right folder.** The troubleshooting
  guide said to put `RESET_PASSWORD.txt` in the save-game `KitsuneCommand/`
  folder, but KC's data folder has lived next to `Saves` since the data dir
  became world-agnostic. It now gives the real locations (Windows, Linux,
  custom `UserDataFolder`), says the server has to be running for the reset
  file to work, and has a new entry for "admin / admin doesn't work" on a
  fresh install.

## [2.10.0] - 2026-10-15

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.10.0)
> · 7daystodiemods.com joins Nexus in the mod manager, for browsing and
> for "Check for updates". The login page now explains where the
> first-run admin password lives. Servers started with `-configfile=`
> get the right file edited. No schema changes, nothing to migrate, and
> the same build still runs on V2.5 through V3.3.

### Added

- **7daystodiemods.com in the mod manager.** The Discover tab has a second
  source next to Nexus Mods: search the site, sort by most downloaded, liked
  or viewed, newest or recently updated, and filter by category, game
  version and server or client side. Rows show likes, downloads, game
  versions, whether the mod is server-side and verified authors, and link to
  the mod's page. The choice of source is remembered. "Check for updates"
  now looks installed mods up on both sites (exact title, or the folder name
  against the site's slug); when a mod is on both, an available update wins
  and the badge links to whichever site has it. Read-only, through the
  site's public API: nothing is downloaded through it, downloads open on
  the site.

- **"Can't sign in?" help on the login page.** There's no default password
  (first boot generates a random one), and nothing on the login page said
  so. A link under Sign In now explains where the first-run password is (the
  server console, and `FIRST_RUN_PASSWORD.txt` in the KitsuneCommand folder
  next to `Saves`) and how to set a new one with `kcresetpw`. It opens on
  its own after a failed sign-in. Static text only: it doesn't reveal server
  paths or whether the install is fresh. In all 8 languages.

### Fixed

- **The config editor edits the file the server actually reads.** A server
  started with `-configfile=something.xml` had `serverconfig.xml` edited
  instead, so changes never took. KC now reads `-configfile` from the
  server's own command line, resolved the way the game does (last one wins,
  `.xml` added when there's no extension, a bare name is in the game
  folder), and falls back to `serverconfig.xml` as before.

- **Login page footer shows "Monitoring | Management | Map" again.** The
  `|` separators in `login.footer` were read by vue-i18n as plural-form
  separators, so the footer only rendered one segment ("MANAGEMENT"). The
  pipes are now escaped as `{'|'}` in all eight locales, and a test guards
  against bare pipes in any locale message.

## [2.9.0] - 2026-10-12

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.9.0)
> · 7 Days to Die 3.3 support. Player inventory, Give Item, the item
> catalog and trader protection work on 3.3 again, and the config editor
> gets a full Sandbox editor. One build still runs on V2.5 through V3.3.
> No schema changes. If your 3.x server already ran "Migrate to 3.0",
> you'll see the banner once more; re-running it only comments out
> `BlockDamagePlayer` and `LootAbundance`.

### Added

- **Sandbox editor for 7D2D 3.x.** 3.0 packed the world/gameplay ruleset
  into one opaque `SandboxCode`, and until now the only way to change it was
  to build the settings in-game, copy the code and paste it into the config
  editor. The config editor now edits it directly. You get all 165 options
  under the game's own category tabs, with the game's names, value labels and
  descriptions. There's a preset picker (built-in, user and modded presets,
  and it recognizes which preset a code already is), search, paste-a-code,
  reset, and "Stop using Sandbox" to go back to the individual serverconfig
  settings. Options the game switches off (Stamina Regen while Stamina Usage
  is None, and so on) are shown as off and say why. The code updates as you
  edit and is saved as `SandboxCode` with the rest of the config. It's the
  same code the game's own copy button gives for those settings, with
  triples in the same order. A note shows when the saved code isn't the one
  the running world started with (it applies on restart).
  - Unlike a per-version table, KC reads the option table from the running
    game (`SandboxOptionManager`, via reflection, `GET /api/config/sandbox`),
    so it's always right for the build it's on. That matters because the
    letters in a code mean different things on different builds (3.2
    shifted every item-tier letter by one).
  - Checked against the real V3.2 (b10) and V3.3 (b18) assemblies: all 165
    options match PackRelay's independently extracted tables (index, default,
    every value, category, encode order). The codec decodes a code captured
    from a live 3.3 server to exactly what that server applied, re-encodes it
    byte for byte, and every built-in preset code decodes cleanly.

### Fixed

- **7D2D 3.3 support: player inventory, give-item and the item catalog
  work again.** KC compiles against V2.5 reference assemblies, and 3.3
  reshaped members it uses: `Bag.GetSlots()` / `Inventory.GetSlots()` are
  gone (both now sit on an `ItemStackGrid`), and `ItemStack.itemValue` /
  `count` and `ItemValue.type` / `Quality` / `UseTimes` turned from fields
  into properties. That still compiles from source but the shipped DLL
  doesn't bind, so on a 3.3 server the player detail page, the inventory
  view and Give Item threw `MissingFieldException` / `MissingMethodException`.
  `Localization.Get` also gained an optional parameter by 3.2, which broke
  the item catalog there too (its `try/catch` couldn't help: the exception
  fires when the method is JIT-compiled, before the `try` runs).
- **Trader protection's server-side enforcement works on 3.2+.**
  `BlockChangeInfo.pos` became `blockValueRef` (which can point at a block
  or a prop) by 3.2, so the `GameManager.ChangeBlocks` and
  `NetPackageSetBlock` filters threw on every block change while
  ktrader was on. They now read the position through the new accessor,
  props included, and if it can't be read they let the change through
  and log one warning rather than blocking every block change.
- New `GameIntegration/GameCompat` binds each of these members by name to
  whatever the running game has (field or property, old or new signature)
  and compiles it to a delegate, so one DLL still runs on V2.5 through
  V3.3. Checked against real V3.2 (b10) and V3.3 (b18) assemblies: every
  game reference in every mod DLL resolves, and the accessors read and write
  the right values. All 18 Harmony patch targets were unchanged in 3.3,
  parameter names included.
- **Sandbox-governed keys re-verified against 3.3.** 3.3 governs the same
  27 keys as 3.1. Separately, `BlockDamagePlayer` and `LootAbundance` have
  been overwritten by the Sandbox since 3.x under different names, so on a
  3.x server serverconfig's values for them are ignored. The editor now
  hides them and the 3.0 migration comments them out. Servers that already
  migrated will see the banner again; re-running it only touches those two
  lines.

### Added

- `tools/GameCompatCheck`: run it against a local 7D2D install after a game
  update to list every game type or member KC's built DLLs reference that the
  new version no longer has. It catches what the compiler can't (fields that
  became properties, new optional parameters). See
  [`docs/REFERENCE-ASSEMBLIES.md`](docs/REFERENCE-ASSEMBLIES.md#checking-a-new-game-version).

## [2.8.2] - 2026-06-04

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.8.2)
> · Patch release — three stability fixes from a live Windows prod box,
> plus the timezone field on the Server Restart panel grows up into a
> host-resolvable dropdown. No new features, no schema changes.

### Fixed

- **No more stack overflow from `LogCallbackEvent` re-entrancy during
  shutdown.** `EventBroadcaster` subscribed to `LogCallbackEvent` and
  broadcast each fired log message over the WebSocket. When KC was
  mid-shutdown and the WebSocket manager had already stopped, the
  inner `Broadcast` threw ("The current state of the manager is not
  Start.") and the catch block called `Log.Warning(...)` — which fired
  another `LogCallbackEvent`, re-entered the same subscriber, threw
  again, logged again, and recursed until the stack overflowed and KC
  crashed. Observed live on a Windows prod box: a botched
  `GracefulRestart` left the WS manager stopped while the event bus
  was still alive, and KC logged "Error in event handler for
  LogCallbackEvent: The requested operation caused a stack overflow."
  dozens of times before the service died. Fix: a `[ThreadStatic]`
  re-entrancy guard scoped to the `LogCallbackEvent` path only (other
  events don't loop back into the logger), and the failure path on
  that path writes to `Console.Error` instead of `Log.Warning` so the
  recursion can't restart.
- **Restart Server no longer probes `systemctl` on Windows.** The
  `POST /api/server/restart` endpoint always tried
  `sudo -n systemctl restart 7daystodie.service` first and waited up to
  5 seconds before falling back to in-game shutdown. On Windows there
  is no `systemctl`, so every restart click wasted ~5s and logged a
  misleading `systemctl restart failed or not available...` warning.
  On a live Windows prod box this code path was the trigger for a
  cascading crash — the fallback in-game shutdown ran concurrent with
  a stuck main-thread operation and snowballed into a stack overflow.
  Fix: new `Core/OsRestartStrategy.cs` picks the path per OS. Windows
  goes straight to in-game shutdown and relies on the service
  supervisor (NSSM `AppExit Restart`, which is its default) to bounce
  7DTD on game exit; an INFO-level log line announces the chosen path
  instead of the warning. Linux behavior is unchanged — systemctl
  first, fall back to in-game shutdown for `Restart=always`. Console
  command `krestart` already uses the OS-agnostic
  `GracefulRestartFeature.TriggerNow` (no shell-out) so it didn't need
  to change.
- **Graceful restart timezone is now host-resolvable.** The
  GracefulRestart feature called
  `TimeZoneInfo.FindSystemTimeZoneById` with whatever string was in
  the persisted config. On .NET Framework 4.8 / Windows, IANA IDs
  like `America/Los_Angeles` aren't recognized, so the tick threw,
  the catch block logged "bad schedule config" every 30 seconds, and
  the daily restart never fired. Observed in the wild with a value
  of `"UTC-5"` (not even an IANA ID) where nobody realized the
  feature was a no-op. Two-part fix: (1) `LoadPersistedSettings`
  now probes the configured timezone, and if it doesn't resolve,
  falls back to `TimeZoneInfo.Local` (or `Utc` if Local is unset),
  logs one INFO line, and persists the corrected value back to the
  DB so the next boot is clean. (2) New `GET /api/server/timezones`
  endpoint returns the runtime-resolvable timezone list sorted by
  UTC offset; the Settings → Server Restart panel now renders a
  PrimeVue `Select` populated from that endpoint instead of a
  free-text input that admins would fill with strings the host
  couldn't parse. Saves `id` (whatever the runtime accepts:
  Windows registry IDs on .NET Framework, IANA on .NET Core),
  shows `displayName` to the user.

## [2.8.1] - 2026-05-29

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.8.1)
> · VIP tiers, join diagnostics, and the PackRelay Launcher land here.
> Supersedes v2.8.0, which shipped without the Windows SkiaSharp native
> (broken map rendering) and self-reported the wrong version.

### Added

- **VIP tiers.** Per-player tiers with a first-login welcome pack and
  recurring tier gifts. New `012_vip_tiers` migration; set a player's
  tier straight from the Players panel.
- **Join diagnostics.** A companion `KitsuneJoinDiag` mod feeds a new
  "Join Attempts" panel - see who tried to connect, when, and why a
  join failed.
- **PackRelay Launcher v0.1.** Scaffold that hooks the main menu
  (`XUiC_MainMenu.OnOpen`) - groundwork for launching straight into a
  PackRelay-published modpack.

### Fixed

- **Windows map rendering no longer breaks on a clean install.** The
  release build sourced `libSkiaSharp.dll` only from version-pinned
  NuGet-cache paths and skipped it with a warning when they weren't
  there, so the v2.8.0 zip shipped without the Windows SkiaSharp native
  and `MapTileRenderer` threw "Unable to load library 'libSkiaSharp'".
  Both Skia natives now come from the committed `src/.../x64/` copies
  (same as `sqlite3.dll`), and a missing native is a hard build error
  instead of a silent skip.
- **Mod version matches the release again.** `ModInfo.xml` was stuck at
  2.7.4, so the in-game mod list disagreed with the release tag. Bumped
  to track the release.

## [2.7.4] - 2026-05-27

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.7.4)
> · Patch release — the KC admin password no longer rotates on new
> worlds. Persistent data (DB, FIRST_RUN / RESET password files) now
> lives in a world-agnostic location.

### Fixed

- **Admin password no longer rotates on world regen.** The KC data dir
  was anchored to `GameIO.GetSaveGameDir()`, which returns the
  *current world's* save folder. Every new world (or any 7DTD boot
  that landed on a different save dir) produced an empty KC database
  and re-ran `AuthService.EnsureAdminExists`, silently rotating the
  admin password and writing a fresh `FIRST_RUN_PASSWORD.txt`.
  Observed on a live server as four "FIRST RUN" blocks in two days,
  each invalidating the operator's stored panel creds with no obvious
  cause. Fix: anchor the data dir to the 7DTD user-data root (parent
  of `Saves/`) so the DB, `appsettings.json` override,
  `FIRST_RUN_PASSWORD.txt`, and `RESET_PASSWORD.txt` survive world
  regen, save deletion, and PackRelay mod re-installs. Includes a
  best-effort one-time migration that copies any existing per-world
  data forward on first boot with the new code. New
  `ConfigManager.ResolveWorldAgnosticDataDir()` is the single source
  of truth — `AuthService` and `WebServerHost` both call it instead
  of duplicating the path walk.

## [2.7.3] - 2026-05-19

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.7.3)
> · Patch release — mods page gets a "Check for Updates" button that
> cross-references installed mods against Nexus, and the mod uploader
> now streams large files to disk instead of buffering in RAM (no more
> OOM on big modpacks).

### Added

- **Mods → Check for Updates** — new button on the Mods page that
  cross-references every installed mod against Nexus by exact-name
  match and surfaces a per-row badge (`update available` / `version
  differs`) linking to the matching Nexus page. Stateless, on-demand —
  no `mod_origins` table or persisted match cache. Skips
  `IsProtected` (KitsuneCommand itself). New
  `Services/ModUpdateService.cs` + `POST /api/mods/check-updates` +
  i18n keys across all eight locales (en/de/fr/es translated;
  ja/ko/zh-CN/zh-TW carry English placeholders pending translation).
  (PR #86)

### Fixed

- **Mod uploader — large modpacks no longer OOM the mod process.**
  `ModsController.UploadMod` was using `MultipartMemoryStreamProvider`,
  which buffers the entire multipart body in RAM — a 500MB modpack
  allocated 500MB+ inside the mod process, enough to OOM-kill prod on
  an 8GB box with the game server already resident. Swapped in
  `MultipartFileStreamProvider` so the upload streams to a temp file
  in constant memory. Temp dir cleaned up in a `finally` block.
  Frontend FileUpload cap bumped 200MB → 1GB to match. (PR #87)

## [2.7.2] - 2026-05-18

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.7.2)
> · Patch release — deploy-script reliability + the first signed
> release. From here on every release zip ships with a SHA-256 sum
> and a minisign signature attached so downloaders can verify
> provenance before extracting.

### Added

- **Signed releases** — every release zip now ships with two
  sidecar files: `<zip>.sha256` (BSD-style sum, `sha256sum -c`-verifiable
  from any platform) and `<zip>.minisig` (minisign Ed25519 signature).
  Verify via `sha256sum -c` + `minisign -Vm <zip> -P <public-key>`.
  Public key + verify instructions live in [`docs/RELEASES.md`](docs/RELEASES.md#verifying-a-release).
  Rationale, key-rotation, and the one-time setup walkthrough in
  [`docs/SIGNING.md`](docs/SIGNING.md). Minisign chosen for parity
  with the PackRelay launcher's updater (also minisign-based) — one
  signing primitive across the product family. (PR #78, kanban #138)
- **Tag-push release workflow** — `.github/workflows/release.yml`
  turns `git tag -a vX.Y.Z && git push --tags` into a draft GitHub
  Release with all three signed assets attached and the body
  auto-pulled from the matching `## [X.Y.Z]` CHANGELOG section.
  Maintainer reviews the draft + clicks Publish. Pre-release tags
  (`-rc.N`, `-beta.N`) get marked prerelease automatically. The
  workflow gracefully degrades when minisign secrets aren't set —
  still produces the zip + .sha256, skips the .minisig with a
  warning. (PR #78, kanban #136)
- README "signed releases" pill in the existing pill row, linking
  to the verify section.

### Fixed

- **`tools/deploy.ps1` heredoc through ssh** — Windows OpenSSH
  joins argv with spaces, not newlines, so multi-line scripts
  passed as `ssh $remote $script` collapsed to one line on the
  remote and bash choked (`bash: line 1: set: -: invalid option`).
  Fix: pipe the heredoc to `ssh ... bash -s` via stdin. Newlines
  survive verbatim. Two call sites changed (snapshot + restore
  phases). Worked around by hand during the v2.7.0 + v2.7.1
  deploys; future v2.7.x deploys can use `tools\deploy.ps1`
  directly from Windows. (PR #77, kanban #145)
- **`tools/deploy.sh` rsync graceful degradation** — native
  Windows Git Bash doesn't ship rsync; previously the script
  died at the sync step. Now detects rsync via `command -v`. If
  present, fast path. If absent, falls back to scp + snapshot
  pattern (parity with `deploy.ps1`). Refactored sync block into
  `sync_via_rsync` + `sync_via_scp_snapshot` helpers. Behavior on
  Linux/macOS unchanged. Real-world tested against prod with rsync
  masked — works end-to-end. (PR #77, kanban #172)

## [2.7.1] - 2026-05-17

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.7.1)
> · Patch release — PackRelay panel readability fixes that landed
> right after v2.7.0 shipped. No backend changes; pure CSS.

### Fixed

- **PackRelay panel — card titles + form labels were washing out** at
  ~3:1 contrast on the dark theme. Bumped `.page-title`, `.p-card-title`,
  `.form-label`, and `.meta-label` to `--kc-text-primary` (#e8eaed) so
  they read at WCAG-AA contrast against the dark card surface. (PR #74)
- **PackRelay cards rendered on a pale default surface** because
  KC's `global.css` set `--p-card-color` (text) but never
  `--p-card-background`, so PrimeVue's stock pale card bled through
  and made the just-brightened labels invisible. Scoped `:deep(.p-card)`
  override in `PackRelayView.vue` forces the card background to
  `--kc-bg-card` with a `--kc-border` outline. (PR #75)



> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.7.0)
> · Marquee feature: **Publish to PackRelay.cloud** from the panel,
> in one click. Plus a sweeping test-suite green-up + license switch
> to PolyForm Noncommercial 1.0.0.

### Added

- **Publish to PackRelay** — new **PackRelay** sidebar entry lets
  server owners publish a curated modpack to packrelay.cloud:
  signed manifest, content-addressed file uploads, idempotent
  re-runs, live progress UI. Five backend stages — C# crypto
  primitives (canonical-JSON + Ed25519 + SHA-256), HTTP client,
  publish orchestrator with parallel uploads, encrypted credentials
  at rest (AES-256-CBC + HMAC-SHA256), controller + Vue tab. 75
  new NUnit cases between them. (PR #66, kanban #129–#133)
- **`CHANGELOG.md`** at repo root, keep-a-changelog 1.1.0 format —
  every release distilled to skim-in-a-minute form with links back
  to the full GitHub release prose. Backfilled v2.0.0 through
  v2.6.4. (PR #66, kanban #137)
- **`docs/RELEASES.md`** documenting the MAJOR.MINOR.PATCH
  convention (semver-ish with KC-shaped edges), today's manual
  release process, and the future automated flow path. (PR #66)
- README pill row — **coverage** badge from Codecov alongside the
  existing CI / release / license / PRs pills. All badge URLs
  canonicalized to `Kitsune-Den/KitsuneCommand`. (PRs #70, #71)

### Changed

- **License switched from MIT to PolyForm Noncommercial 1.0.0.**
  Like MIT (read, fork, modify, redistribute, build on it) with
  one carve-out: no commercial use. Personal use, research, hobby
  projects, nonprofits, education, and government use all
  explicitly permitted. Commercial license available on request.
  Not OSI-approved by design. README + LICENSE updated; matching
  changes landed on companion repos (PackRelay Cloud, Kitsunebi
  Cloud) in parallel. (PR #71)
- **Coverage workflow refresh** — concurrency cancel-in-progress
  on the branch/PR ref (cuts duplicate-run CI minutes ~50%), npm
  cache, codecov-action v4 → v5, token-aware for future
  visibility-toggle, `fail_ci_if_error: true` so a broken upload
  doesn't silently leave the badge stale, `flags: frontend` for
  when backend coverage lands later. (PR #69)
- **PackRelay panel styling** — switched the new PackRelay view
  from stock Tailwind utility classes to KC's existing
  `--kc-text-secondary` / `--kc-bg-card` / `--kc-border` CSS
  variables. Labels and field hints had been washing out at
  ~3:1 contrast on the dark theme; now ~5.4:1 (WCAG AA). Cards
  get a visible 1.5rem gap + internal dividers. (PR #68)
- **PackRelay sidebar entry** finally lands between Mods and
  Backups — the route + view shipped in #66 but the `navItems`
  array wiring was missed; this paints it. (PR #67)

### Fixed

- **`AuthService.ChangePassword` test** asserts against the
  correct `UpdatePassword(id, hash)` shape. The test had drifted
  from a production fix that landed earlier — the old
  `Update(account)` path silently dropped `password_hash`
  changes; the test was still asserting the buggy version. (PR #66)
- **`Mods/KitsuneCommand/x64/sqlite3.dll` now copies to bin output**
  via a `<None CopyToOutputDirectory>` rule in
  `KitsuneCommand.csproj`. Plus a new
  `TestAssemblySetUp.cs` that preloads `x64/sqlite3.dll` via
  `LoadLibrary` so `[DllImport("sqlite3")]` resolves under net48
  testhost — mirrors what `ModEntry.cs` does at production
  runtime. Unblocked 32 previously-failing DB-backed integration
  tests. (PR #66)

### Internal

- **Test suite: 32 failed / 30 passed → 0 failed / 177 passed /
  3 skipped.** Net-new tests breakdown:
  - 46 PackRelay crypto primitives (RFC 8032 Ed25519 vector,
    canonical-JSON byte-identical match with the cloud's TS
    reference, SHA-256 known-vectors, chunk-boundary correctness)
  - 17 PackRelay HTTP client (mock HttpMessageHandler over every
    endpoint, multipart chunking, error code passthrough)
  - 12 PackRelay publish orchestrator (file walking, sidecar
    exclusion, hash dedup, parallel upload-missing, manifest
    signature round-trip verify, 409 idempotent soft success)
  - 29 PackRelay settings storage (AES+HMAC roundtrip, tamper
    detection at every wire-format segment, no-plaintext-on-disk
    via raw SQLite read)
  - 11 publish job tracker (allocation race, defensive snapshots)
  - Plus the 32 previously-failing DB-backed tests now green via
    the sqlite preload fix.
  - 3 skips are intentional `[Ignore]` cases for paths that need
    a live 7DTD process to exercise.
- 28 build warnings remain, all in `RuntimeInfoShim` and
  `build-sqlite` (pre-existing, unrelated to this work).

## [2.6.4] - 2026-05-13

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.6.4)
> · Folds v2.6.3 (bumped on main but never tagged) into this release.

### Added

- **Modpack** feature — admin curates installed mods into a player-facing
  bundle, builds a zip, three-state workflow (draft → published → archived).
  Once published, a top-right download CTA appears on the login page so
  players can grab matching client-side mods without a panel account.
  Anonymous metadata + download endpoints, atomic temp-file zip build.
  (PR #64)
- **Graceful Restart** — daily restarts with player-friendly in-game
  countdown warnings. Configurable warning ladder, IANA-timezone schedule
  (DST-aware), `krestart [minutes]` console command, manual "Restart Now"
  button. Replaces the systemd-timer + shell-script stopgap from v2.6.1.
  (PRs #57, #58)
- **German, French, Spanish locales** — ~250 keys / 30 namespaces in each.
  Brings the supported locale count to 8 total.
  (PRs #59, #61, #62)
- **Favicon refresh** — regenerated all four variants from the brand logo,
  driven by `tools/regen-favicons.py` (Pillow only, single-source-of-truth).
  (PR #60)

### Fixed

- **Backups silent write loss** — `BackupService` had a redundant
  `conn.Open()` on every method (six call sites). The custom
  `System.Data.SQLite` build silently dropped INSERT/UPDATE after a
  double-Open. ZIPs appeared on disk but the audit table stayed empty.
  (PR #56)

### Changed

- README — features list now reflects Vote Rewards (was missed in v2.6.2's
  README pass), Graceful Restart, Trader Zone Toggle, and Modpack.
  (PRs #63, #65)

## [2.6.2] - 2026-04-30

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.6.2)

### Added

- **Vote-for-Rewards integration** — admin lists their server on
  7daystodie-servers.com (and pluggable future providers); when players vote,
  KC dispatches a reward (Points / VIP Gift; CD Key reserved). Two trigger
  paths share an idempotent insert-first grant primitive: 60s background
  sweep + `/vote` chat command, both guarded by a `vote_grants` unique index
  on `(provider, steam_id, vote_date)` so concurrent sweeps + races against
  `/vote` can't double-grant. EOS-based player ID resolution to match V2's
  cross-platform identity. (PRs #46, #47, #48, #49, #50, #51, #53, #54)
- **`/help`, `/commands`, `/?` chat commands** — players list every enabled
  command on the server, grouped by feature (Home, Teleport, Points, Store,
  VIP, Tickets, Blood Moon, Vote Rewards). Only enabled groups appear. (PR #44)
- **Panel screenshots in README** — eight click-to-zoom panels covering the
  main admin surfaces. (PRs #42, #43)
- `docs/troubleshooting.md` — new troubleshooting index covering the V2.x
  EOS migration's "N/A server browser" downstream effect. (PR #45)

## [2.6.1] - 2026-04-26

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.6.1)
> · Patch rollup; especially relevant if running behind Cloudflare Tunnel,
> on Linux, or with the Discord bot enabled.

### Added

- **`kcresetpw` console command** — admin password recovery from the 7D2D
  game console, telnet, or KC's Console view. `kcresetpw <username>
  <newpassword>`, min 8 chars, admin-only. (PR #37)

### Fixed

- **Discord "Server Online" notification** — was racing the bot's gateway
  handshake (~1.3s gap). Two-flag tracking (`_gameStarted` + `_botReady`)
  now fires exactly when both are true, idempotently across reconnects.
  (PR #40)
- **WebSocket Live badge on prod** — WebSocketSharp's strict Host-header
  validation rejected Cloudflared's forwarded `panel.example.com` host. New
  example tunnel config in `docs/cloudflared-tunnel.example.yml`; six other
  prod-only failure modes indexed in `docs/troubleshooting.md`. The
  WebSocket endpoint also moved from `/ws` to `/kctunnel`.
  (PRs #38, #39)
- **Map view on Linux** — SkiaSharp's `[DllImport("dl")]` had no Mono dllmap.
  Ships `SkiaSharp.dll.config` with the proper mapping; build scripts now
  copy `libSkiaSharp.so` to `x64/` (not `linux-x64/`). (PR #34)
- **Settings → Change Password** — now routes through `UpdatePassword(id,
  hash)` instead of the generic `Update(account)` that silently dropped
  `password_hash` changes. (PR #36)

### Changed

- **Login + sidebar polish** — KC logo above the brand mark in the sidebar
  + on the login page; password input full-width; language selector moved
  to the login footer; fox-head favicon. (PRs #33, #35)

## [2.6.0] - 2026-04-23

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.6.0)

### Added

- **Smart mod upload** — Mods Manager handles real-world zip shapes that
  previously broke metadata detection: case-insensitive recursive walk for
  `ModInfo.xml`, Windows-zipped backslash-path normalization, mod-pack
  support (multiple `ModInfo.xml` per zip = multiple installs), Nexus
  suffix stripping, auto-generated minimal `ModInfo.xml` for missing ones.
- **Day/Night Cycle visual widget** in the Config Editor — slider + warm/cool
  split bar + compact day/night minute spinners.
- **Discord restart-required banner** — first-time bot setup needed a
  restart to take effect; now a yellow banner with an inline "Restart now"
  button appears after save.

### Changed

- **Config Editor** — rewritten help text for every field with vanilla
  reference numbers; group reshape (World / Player / Gameplay / Block
  Damage); humanized labels via `formatFieldLabel` fallback.
- **Reverse-proxy URL compat** — login fetch uses a relative path;
  WebSocket connects on same origin unless the page is at `:8890` directly.
  Works through HTTPS proxies (Cloudflare Tunnel, Caddy, nginx).
- **Mod version is dynamic** — `ModInfo.xml` is the single source of truth,
  read at startup into `ModEntry.ModVersion`, exposed via
  `/api/server/info`, consumed by the sidebar badge + Dashboard info row.
- **Dashboard layout** — KitsuneCommand row back on the info card middle
  slot so Local IP + Public IP align on the final row.

## [2.5.0] - 2026-04-22

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.5.0)

### Added

- **Trader Protection Toggle** — admins can temporarily disable trader-area
  block protection to clean up broken blocks via the `ktrader on|off`
  console command. Server-side enforcement via Harmony prefixes on
  `GameManager.ChangeBlocks` + `NetPackageSetBlock.ProcessPackage` so it
  holds against modded clients that bypass client-side checks.
- **KitsuneTraderUnlock** companion client mod — drop-in client mod for V2's
  locked-down client. Skips patching on dedicated servers (batchmode) so
  it's safe to sync to a shared Mods directory.
- **Server Auto-Update** — web UI for `AutoUpdate`, branch, Steam credentials.
  systemd `ExecStartPre` hook (`kitsune-pre-start.sh`) handles steamcmd
  update + log rotation + "sticky" `serverconfig.xml` restore.
- **Restart button on Server Control**.
- **Dashboard reachability indicator** + port-inline IP display.

### Changed

- **Config Editor** — card layout + dark theme.

### Fixed

- **Config Editor saves persist across restarts** — `.bak` was being
  captured BEFORE edits and restored on every start, wiping saves.
- Linux/Mono compat: `System.ComponentModel.DataAnnotations.dll` HintPath
  fix.
- Missing i18n keys for `common.reload` and `common.warning`.

## [2.2.1] - 2026-04-02

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.2.1)
> · **Critical fix — nobody could log in on v2.2.0.**

### Fixed

- **Login authentication** — OWIN OAuth `/token` endpoint doesn't work
  under 7D2D's Unity/Mono runtime, and `BCrypt.Net.BCrypt.Verify()` produces
  incorrect results. Workaround: standalone login endpoint on port **8890**
  bypasses the broken OWIN OAuth middleware; BCrypt hash-and-compare
  workaround re-hashes input with stored salt instead of using broken
  `Verify()`.

### Added

- **Built-in static file server** on port 8890 serves the Vue frontend.
- **API reverse proxy** forwards authenticated `/api/*` requests to port 8888.
- **Emergency password reset** — place a `RESET_PASSWORD.txt` in the
  save-game `KitsuneCommand` folder to recover admin access.

### Changed

- **New port — web panel moves to 8890** (was 8888).

## [2.2.0] - 2026-03-09

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.2.0)
>
> ⚠️ **Login was broken on this release.** See v2.2.1.

### Added

- **Linux support** — same release zip works on both Windows and Linux.
  Auto-detects OS and loads the correct native libraries.
- **Cross-platform native library loading** — `dlopen` on Linux,
  `LoadLibrary` on Windows, with Mono `mono_dllmap_insert` for runtime
  DLL mapping.
- **Built System.Data.SQLite from source** with `SQLITE_STANDARD` define —
  the NuGet binary uses obfuscated P/Invoke names that break Mono DLL
  mapping on Linux.
- **Official `sqlite3.dll`** from sqlite.org for Windows (the NuGet
  `SQLite.Interop.dll` doesn't export standard SQLite C API functions).
- **PlatformHelper** utility for cross-platform OS detection.
- **Build scripts** support `-Platform` parameter (`windows`, `linux`,
  `both`).
- `System.ComponentModel.DataAnnotations.dll` shipped with the mod
  (required by ASP.NET Web API, not included in Unity's Mono).

## [2.1.0] - 2026-03-06

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.1.0)

### Added

- **Player Cards view** — toggle between card grid and table view on the
  Players page. Cards show avatar, level, zombie kills, deaths, health bar,
  position, plus quick actions (view details, edit metadata, PM, give items,
  kick/ban).
- **Player metadata** — custom name colors per player (panel + in-game
  chat), custom tags (VIP, Supporter, Moderator), admin notes, panel-side
  in-game admin level change.
- **Ticket system** — in-game player support tickets, view/respond/manage
  from the panel.
- **Give Items dialog** — give items to players directly from the panel
  with name, count, quality.
- README banner logo.

### Fixed

- **WebSocket events not reaching frontend** — `EventBroadcaster` was
  serializing JSON in PascalCase while the frontend expected camelCase.
- **WebSocket idle disconnects** — disabled WebSocketSharp's `KeepClean`
  auto-close behavior.
- **Dashboard text contrast** — PrimeVue `Card` component was overriding
  text color via CSS variable.
- **Nav active state** — Dashboard was always highlighted due to Vue Router
  prefix-matching on `/`.

## [2.0.0] - 2026-03-04

> [Full notes](https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.0.0)

Clean-room V2 rewrite of [ServerKit](https://github.com/IceCoffee1024/7DaysToDie-ServerKit).
The 2.0 cut, not a continuation of v1.x.

### Added

- **Web Dashboard** — real-time server stats, player count, FPS, memory,
  game day/time.
- **GPS Map** — live Leaflet map with player markers and SkiaSharp tile
  rendering.
- **Web Console** — execute server commands from the browser with log
  streaming.
- **Player Management** — view online/offline players, inventories,
  kick/ban.
- **Economy System** — Points, sign-in rewards, configurable shop, CD keys,
  VIP gifts.
- **Teleportation** — home, city, friend teleport.
- **Self-hoster tools** — Server Control, Config Editor, Mods Manager, Auto
  Backup, Task Scheduler.
- **5 languages** — English, Japanese, Korean, Chinese Simplified, Chinese
  Traditional.

### Tech stack

| Layer | Technology |
|---|---|
| Backend | C# 11 / .NET Framework 4.8 / OWIN / ASP.NET Web API 2 |
| Frontend | Vue 3 / TypeScript 5 / Vite 6 / PrimeVue 4 |
| Database | SQLite / Dapper |
| Auth | OAuth2 with BCrypt password hashing |
| Map | SkiaSharp tile rendering + Leaflet |

### Known issues

- `libSkiaSharp.dll` not included; manual add to `x64/` from SkiaSharp 2.80.4
  NuGet package required for map tile rendering.

---

[Unreleased]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.14.3...HEAD
[2.14.3]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.14.2...v2.14.3
[2.14.2]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.14.1...v2.14.2
[2.14.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.14.0...v2.14.1
[2.14.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.13.1...v2.14.0
[2.13.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.13.0...v2.13.1
[2.13.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.12.1...v2.13.0
[2.12.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.12.0...v2.12.1
[2.12.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.11.1...v2.12.0
[2.11.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.11.0...v2.11.1
[2.11.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.10.1...v2.11.0
[2.10.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.10.0...v2.10.1
[2.10.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.9.0...v2.10.0
[2.9.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.8.2...v2.9.0
[2.8.2]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.8.1...v2.8.2
[2.8.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.7.4...v2.8.1
[2.7.4]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.7.3...v2.7.4
[2.7.3]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.7.2...v2.7.3
[2.7.2]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.7.1...v2.7.2
[2.7.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.7.0...v2.7.1
[2.7.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.6.4...v2.7.0
[2.6.4]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.6.2...v2.6.4
[2.6.2]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.6.1...v2.6.2
[2.6.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.6.0...v2.6.1
[2.6.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.5.0...v2.6.0
[2.5.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.2.1...v2.5.0
[2.2.1]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.2.0...v2.2.1
[2.2.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.1.0...v2.2.0
[2.1.0]: https://github.com/Kitsune-Den/KitsuneCommand/compare/v2.0.0...v2.1.0
[2.0.0]: https://github.com/Kitsune-Den/KitsuneCommand/releases/tag/v2.0.0
