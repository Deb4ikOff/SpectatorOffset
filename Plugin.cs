using IPA;
using IPA.Logging;
using HarmonyLib;
using System;
using BeatSaberMarkupLanguage.Util;
using SpectatorOffset.UI;

namespace SpectatorOffset
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        private static Harmony _harmony;
        internal static Logger Log { get; private set; }

        [Init]
        public void Init(Logger logger)
        {
            Log = logger;
            Log.Info("SpectatorOffset initialized");
        }

        [OnStart]
        public void OnStart()
        {
            try
            {
                SpectatorConfig.Load();

                Log.Info("Applying Harmony patches...");
                _harmony = new Harmony("com.spectator.offset");
                _harmony.PatchAll();

                MainMenuAwaiter.MainMenuInitializing += SpectatorFlowCoordinator.RegisterButton;

                Log.Info("SpectatorOffset loaded successfully!");
            }
            catch (Exception ex)
            {
                Log.Error($"Failed to load: {ex.Message}");
            }
        }

        [OnExit]
        public void OnExit()
        {
            MainMenuAwaiter.MainMenuInitializing -= SpectatorFlowCoordinator.RegisterButton;
            SpectatorFlowCoordinator.UnregisterButton();
            _harmony?.UnpatchSelf();
        }
    }
}
