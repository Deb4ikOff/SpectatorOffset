using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Parser;
using BeatSaberMarkupLanguage.ViewControllers;

namespace SpectatorOffset.UI
{
    [ViewDefinition("SpectatorOffset.UI.settings.bsml")]
    [HotReload(RelativePathToLayout = @"settings.bsml")]
    public class SpectatorViewController : BSMLAutomaticViewController
    {
        [UIParams]
        private readonly BSMLParserParams _parserParams = null;

        [UIValue("Enabled")]
        public bool Enabled
        {
            get => SpectatorConfig.Instance.Enabled;
            set
            {
                SpectatorConfig.Instance.Enabled = value;
                NotifyPropertyChanged();
            }
        }

        [UIValue("OffsetX")]
        public float OffsetX
        {
            get => SpectatorConfig.Instance.OffsetX;
            set
            {
                SpectatorConfig.Instance.OffsetX = value;
                NotifyPropertyChanged();
            }
        }

        [UIValue("OffsetY")]
        public float OffsetY
        {
            get => SpectatorConfig.Instance.OffsetY;
            set
            {
                SpectatorConfig.Instance.OffsetY = value;
                NotifyPropertyChanged();
            }
        }

        [UIValue("OffsetZ")]
        public float OffsetZ
        {
            get => SpectatorConfig.Instance.OffsetZ;
            set
            {
                SpectatorConfig.Instance.OffsetZ = value;
                NotifyPropertyChanged();
            }
        }

        [UIValue("RotationX")]
        public float RotationX
        {
            get => SpectatorConfig.Instance.RotationX;
            set
            {
                SpectatorConfig.Instance.RotationX = value;
                NotifyPropertyChanged();
            }
        }

        [UIValue("RotationY")]
        public float RotationY
        {
            get => SpectatorConfig.Instance.RotationY;
            set
            {
                SpectatorConfig.Instance.RotationY = value;
                NotifyPropertyChanged();
            }
        }

        [UIValue("RotationZ")]
        public float RotationZ
        {
            get => SpectatorConfig.Instance.RotationZ;
            set
            {
                SpectatorConfig.Instance.RotationZ = value;
                NotifyPropertyChanged();
            }
        }

        [UIAction("save-settings")]
        public void SaveSettings()
        {
            SpectatorConfig.Instance.Save();
            Plugin.Log?.Info("Settings saved via UI button!");
        }

        [UIAction("reset-settings")]
        public void ResetSettings()
        {
            Enabled = true;
            OffsetX = 0.0f;
            OffsetY = 0.0f;
            OffsetZ = 0.0f;
            RotationX = 0.0f;
            RotationY = 0.0f;
            RotationZ = 0.0f;

            _parserParams?.EmitEvent("refresh-values");
            SpectatorConfig.Instance.Save();
            Plugin.Log?.Info("Settings reset to defaults!");
        }
    }
}
