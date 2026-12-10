using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SpectatorOffset
{
    [HarmonyPatch(typeof(SmoothCamera))]
    public static class SmoothCameraPatch
    {
        // Кэшируем FieldInfo один раз, чтобы не нагружать CPU каждый кадр
        private static readonly FieldInfo MainCameraField = typeof(SmoothCamera).GetField(
            "_mainCamera",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        [HarmonyPatch("LateUpdate")]
        [HarmonyPostfix]
        public static void LateUpdatePostfix(SmoothCamera __instance)
        {
            var cfg = SpectatorConfig.Instance;
            if (cfg == null || __instance == null)
                return;

            // Горячая перезагрузка настроек по нажатию клавиши (по умолчанию F6)
            if (cfg.ReloadKey != KeyCode.None && Input.GetKeyDown(cfg.ReloadKey))
            {
                SpectatorConfig.Load();
                cfg = SpectatorConfig.Instance;
            }

            if (!cfg.Enabled || MainCameraField == null)
                return;

            var mainCamera = MainCameraField.GetValue(__instance) as MainCamera;
            if (mainCamera == null)
                return;

            // 1. Применяем поворот (в локальных осях камеры)
            Quaternion customRotation = Quaternion.Euler(cfg.RotationX, cfg.RotationY, cfg.RotationZ);
            __instance.transform.rotation = __instance.transform.rotation * customRotation;

            // 2. Применяем смещение относительно позиции головы с учетом направления взгляда
            Vector3 headPos = mainCamera.position;
            Vector3 worldOffset =
                (__instance.transform.right * cfg.OffsetX) +
                (__instance.transform.up * cfg.OffsetY) +
                (__instance.transform.forward * cfg.OffsetZ);

            __instance.transform.position = headPos + worldOffset;
        }
    }
}
