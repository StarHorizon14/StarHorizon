using Robust.Shared;
using Robust.Shared.Configuration;
using Robust.Shared.Utility;

namespace Content.Shared._Horizon.CCVar
{
    [CVarDefs]
    public sealed class HorizonCCVars : CVars
    {
        /*
         * SS12 3D view, effects ported from Goobstation's nullspace
         */
        /// <summary>A beam from the camera in the look direction while a flashlight the player holds or wears is on.</summary>
        public static readonly CVarDef<bool> Render3DFxFlashlight =
            CVarDef.Create("render3d.fx.flashlight", true, CVar.CLIENTONLY | CVar.ARCHIVE);

        /// <summary>Steps, sway, lean into strafing and breathing of the camera.</summary>
        public static readonly CVarDef<bool> Render3DFxMotion =
            CVarDef.Create("render3d.fx.motion", true, CVar.CLIENTONLY | CVar.ARCHIVE);

        /// <summary>
        ///     Things without a shape rule are as thick as their art is big: an item by its narrow side, a standing object by
        ///     its width; the back of the slab is the sprite again instead of a dark copy.
        /// </summary>
        public static readonly CVarDef<bool> Render3DFxSizeThickness =
            CVarDef.Create("render3d.fx.size_thickness", true, CVar.CLIENTONLY | CVar.ARCHIVE);

        /// <summary>Doors open by sliding: airlock leaves part to the sides, shutters and firelocks rise.</summary>
        public static readonly CVarDef<bool> Render3DFxDoorSlide =
            CVarDef.Create("render3d.fx.door_slide", true, CVar.CLIENTONLY | CVar.ARCHIVE);

        /// <summary>Film grain over the 3D view.</summary>
        public static readonly CVarDef<bool> Render3DFxGrain =
            CVarDef.Create("render3d.fx.grain", true, CVar.CLIENTONLY | CVar.ARCHIVE);

        /*
         * Barks (Звуки речи)
         */
        public static readonly CVarDef<bool> BarksEnabled =
            CVarDef.Create("barks.enabled", true, CVar.SERVER | CVar.REPLICATED | CVar.ARCHIVE);

        public static readonly CVarDef<float> BarksMaxPitch =
            CVarDef.Create("barks.max_pitch", 1.5f, CVar.SERVER | CVar.REPLICATED | CVar.ARCHIVE);

        public static readonly CVarDef<float> BarksMinPitch =
            CVarDef.Create("barks.min_pitch", 0.6f, CVar.SERVER | CVar.REPLICATED | CVar.ARCHIVE);

        public static readonly CVarDef<float> BarksMinDelay =
            CVarDef.Create("barks.min_delay", 0.1f, CVar.SERVER | CVar.REPLICATED | CVar.ARCHIVE);

        public static readonly CVarDef<float> BarksMaxDelay =
            CVarDef.Create("barks.max_delay", 0.6f, CVar.SERVER | CVar.REPLICATED | CVar.ARCHIVE);

        public static readonly CVarDef<bool> ReplaceTTSWithBarks =
            CVarDef.Create("barks.replace_tts", true, CVar.CLIENTONLY | CVar.ARCHIVE);

        public static readonly CVarDef<float> BarksVolume =
            CVarDef.Create("barks.volume", 1f, CVar.CLIENTONLY | CVar.ARCHIVE);

        /// <summary>
        ///     URL of the Discord webhook which will relay bans.
        /// </summary>
        public static readonly CVarDef<string> DiscordBanWebhook =
            CVarDef.Create("discord.ban_webhook", string.Empty, CVar.SERVERONLY | CVar.CONFIDENTIAL);

        public static readonly CVarDef<bool> EnableCustomFonts =
            CVarDef.Create("lang.enable_fonts", true, CVar.CLIENTONLY | CVar.ARCHIVE);

        /*
         * Shutdown Controller (Таймер рестарта)
         */

        /// <summary>
        /// Включить систему автоматического рестарта.
        /// </summary>
        public static readonly CVarDef<bool> ShutdownEnabled =
            CVarDef.Create("shutdown.enabled", false, CVar.SERVERONLY);

        /// <summary>
        /// Длительность раунда в часах, по достижении которой (по таймеру раунда в лаунчере) происходит рестарт.
        /// </summary>
        public static readonly CVarDef<int> ShutdownRoundHours =
            CVarDef.Create("shutdown.round_hours", 48, CVar.SERVERONLY);

        /// <summary>
        /// За сколько минут до рестарта вызывать шаттл эвакуации.
        /// </summary>
        public static readonly CVarDef<int> ShutdownShuttleTime =
            CVarDef.Create("shutdown.shuttle_time", 20, CVar.SERVERONLY);

        /// <summary>
        ///     Path to discord_sponsors.txt file
        /// </summary>
        public static readonly CVarDef<string> SponsorSystemDiscordSponsorsPath =
            CVarDef.Create("sponsor.discord_sponsors_path", "sponsorSystem/warp/discord_sponsors.txt", CVar.SERVERONLY);

        /// <summary>
        ///     Path to disposable.txt file
        /// </summary>
        public static readonly CVarDef<string> SponsorSystemDisposablePath =
            CVarDef.Create("sponsor.disposable_path", "sponsorSystem/warp/disposable.txt", CVar.SERVERONLY);

        /// <summary>
        ///     Path to sponsor_items.txt file
        /// </summary>
        public static readonly CVarDef<string> SponsorSystemItemsPath =
            CVarDef.Create("sponsor.items_path", "sponsorSystem/sponsor_items.txt", CVar.SERVERONLY);

        /*
         * Очистка мусора (Trash Cleanup)
         */

        /// <summary>
        /// Включена ли автоматическая очистка мусора.
        /// </summary>
        public static readonly CVarDef<bool> TrashCleanupEnabled =
            CVarDef.Create("trash.cleanup_enabled", true, CVar.SERVERONLY);

        /// <summary>
        /// Интервал в секундах между очистками мусора.
        /// </summary>
        public static readonly CVarDef<float> TrashCleanupInterval =
            CVarDef.Create("trash.cleanup_interval", 600f, CVar.SERVERONLY);

        /// <summary>
        /// Задержка в секундах после начала раунда перед активацией очистки мусора.
        /// </summary>
        public static readonly CVarDef<float> TrashCleanupStartDelay =
            CVarDef.Create("trash.cleanup_start_delay", 600f, CVar.SERVERONLY);

        /// <summary>
        /// Удалять ли периодически дешёвые предметы, дрейфующие в открытом космосе вне гридов.
        /// </summary>
        public static readonly CVarDef<bool> SpaceLitterCleanupEnabled =
            CVarDef.Create("trash.space_cleanup_enabled", true, CVar.SERVERONLY);

        /// <summary>
        /// Интервал в секундах между очистками космоса от дешёвых предметов.
        /// </summary>
        public static readonly CVarDef<float> SpaceLitterCleanupInterval =
            CVarDef.Create("trash.space_cleanup_interval", 1800f, CVar.SERVERONLY);

        /// <summary>
        /// Предметы (или стопки) дороже этой цены очистка космоса не трогает.
        /// </summary>
        public static readonly CVarDef<float> SpaceLitterCleanupMaxPrice =
            CVarDef.Create("trash.space_cleanup_max_price", 100f, CVar.SERVERONLY);

        /// <summary>
        /// Усыплять ли NPC, рядом с которыми нет живых игроков.
        /// </summary>
        public static readonly CVarDef<bool> NpcPauseWhenNoPlayersInRange =
            CVarDef.Create("npc.pause_when_no_players_in_range", true, CVar.SERVERONLY);

        /// <summary>
        /// Расстояние (в метрах) до ближайшего живого игрока, дальше которого NPC засыпает.
        /// </summary>
        public static readonly CVarDef<float> NpcPlayerPauseDistance =
            CVarDef.Create("npc.player_pause_distance", 1000f, CVar.SERVERONLY);

        /// <summary>
        /// Включение/отключение автоматического удаления мелких гридов.
        /// </summary>
        public static readonly CVarDef<bool> AutoGridCleanupEnabled =
            CVarDef.Create("shuttle.grid_cleanup_enabled", true, CVar.SERVERONLY | CVar.ARCHIVE);

        /// <summary>
        /// Включение/отключение автоматического удаления брошенных шаттлов.
        /// </summary>
        public static readonly CVarDef<bool> AutoDeleteEnabled =
            CVarDef.Create("shuttle.autodelete_enabled", false, CVar.SERVERONLY | CVar.ARCHIVE,
                "Отключить или включить автоудаление шаттлов.");
        /*
         * Посадочные площадки
         */

        /// <summary>
        /// Какая доля тайлов шаттла должна быть над тайлами посадочной площадки, чтобы он мог сесть.
        /// Если после посадки доля стала меньше (тайлы площадки убрали), шаттл взлетает сам.
        /// </summary>
        public static readonly CVarDef<float> ShuttleLandingMinCoverage =
            CVarDef.Create("shuttle.landing_min_coverage", 1f, CVar.SERVERONLY | CVar.ARCHIVE);

        /// <summary>
        /// Максимальная скорость шаттла относительно площадки, при которой он может сесть.
        /// </summary>
        public static readonly CVarDef<float> ShuttleLandingMaxSpeed =
            CVarDef.Create("shuttle.landing_max_speed", 5f, CVar.SERVERONLY | CVar.ARCHIVE);

        /*
         * Планетки
         */
        public static readonly CVarDef<bool> SpawnPlanets =
            CVarDef.Create("game.spawn_roundstart_planets", false, CVar.SERVERONLY);

        /// <summary>
        /// Если true, вызов эвакуационного шаттла через коммуникационную консоль заблокирован.
        /// </summary>
        public static readonly CVarDef<bool> EvacBlocked =
            CVarDef.Create("shuttle.evac_blocked", true, CVar.SERVERONLY);

    }
}
