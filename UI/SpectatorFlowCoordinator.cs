using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;
using HMUI;
using UnityEngine;

namespace SpectatorOffset.UI
{
    public class SpectatorFlowCoordinator : FlowCoordinator
    {
        private SpectatorViewController _viewController;
        private static SpectatorFlowCoordinator _flowCoordinator;
        private static MenuButton _menuButton;

        public static void RegisterButton()
        {
            if (_menuButton != null) return;
            _menuButton = new MenuButton("Spectator Offset", "Adjust spectator camera offset and rotation", ShowMenu, true);
            MenuButtons.Instance.RegisterButton(_menuButton);
            Plugin.Log?.Info("SpectatorOffset menu button registered!");
        }

        public static void UnregisterButton()
        {
            if (_menuButton == null) return;
            MenuButtons.Instance?.UnregisterButton(_menuButton);
            _menuButton = null;
        }

        private static void ShowMenu()
        {
            if (_flowCoordinator == null)
            {
                _flowCoordinator = BeatSaberUI.CreateFlowCoordinator<SpectatorFlowCoordinator>();
            }
            BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(_flowCoordinator);
        }

        protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
        {
            if (firstActivation)
            {
                SetTitle("Spectator Offset");
                showBackButton = true;
                _viewController = BeatSaberUI.CreateViewController<SpectatorViewController>();
                ProvideInitialViewControllers(_viewController);
            }
        }

        protected override void BackButtonWasPressed(ViewController topViewController)
        {
            // Автоматически сохраняем конфиг при выходе по стрелке назад (<)
            SpectatorConfig.Instance.Save();
            BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(this);
        }
    }
}
