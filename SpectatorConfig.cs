using System;
using System.IO;
using UnityEngine;

namespace SpectatorOffset
{
    [Serializable]
    public class SpectatorConfig
    {
        public bool Enabled = true;

        // Смещение камеры относительно головы (в метрах)
        public float OffsetX = 0.0f;   // Влево / Вправо
        public float OffsetY = 0.0f;   // Вниз / Вверх
        public float OffsetZ = 0.0f;  // Назад / Вперед

        // Поворот камеры (в градусах)
        public float RotationX = 0.0f; // Наклон вверх / вниз (Pitch)
        public float RotationY = 0.0f; // Поворот влево / вправо (Yaw)
        public float RotationZ = 0.0f; // Наклон головы к плечу / завал горизонта (Roll)

        // Клавиша для перезагрузки конфига прямо во время игры
        public KeyCode ReloadKey = KeyCode.F6;

        private static string ConfigPath => Path.Combine(
            Environment.CurrentDirectory,
            "UserData",
            "SpectatorOffset.json"
        );

        private static SpectatorConfig _instance;

        public static SpectatorConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Load();
                }
                return _instance;
            }
        }

        public static SpectatorConfig Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    var config = JsonUtility.FromJson<SpectatorConfig>(json);
                    if (config != null)
                    {
                        _instance = config;
                        // Перезаписываем файл, чтобы в старом JSON появились новые поля
                        _instance.Save();
                        Plugin.Log?.Info($"Config loaded: Offset({config.OffsetX}, {config.OffsetY}, {config.OffsetZ}), Rot({config.RotationX}, {config.RotationY}, {config.RotationZ})");
                        return _instance;
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Log?.Error($"Error loading config: {ex.Message}");
            }

            _instance = new SpectatorConfig();
            _instance.Save();
            return _instance;
        }

        public void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonUtility.ToJson(this, true);
                File.WriteAllText(ConfigPath, json);
            }
            catch (Exception ex)
            {
                Plugin.Log?.Error($"Error saving config: {ex.Message}");
            }
        }
    }
}
