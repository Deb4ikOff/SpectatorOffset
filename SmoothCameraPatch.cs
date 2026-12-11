using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SpectatorOffset
{
    [HarmonyPatch(typeof(SmoothCamera))]
    public static class SmoothCameraPatch
    {
        private static readonly FieldInfo MainCameraField = typeof(SmoothCamera).GetField(
            "_mainCamera",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        private static Quaternion _lastAppliedRotation = Quaternion.identity;
        private static bool _hasAppliedLastFrame = false;

        [HarmonyPatch("LateUpdate")]
        [HarmonyPrefix]
        public static void LateUpdatePrefix(SmoothCamera __instance)
        {
            if (__instance == null || !_hasAppliedLastFrame)
                return;

            // Возвращаем камере её чистый сглаженный поворот перед тем, как игра посчитает новый кадр
            __instance.transform.rotation = __instance.transform.rotation * Quaternion.Inverse(_lastAppliedRotation);
            _hasAppliedLastFrame = false;
        }

        [HarmonyPatch("LateUpdate")]
        [HarmonyPostfix]
        public static void LateUpdatePostfix(SmoothCamera __instance)
        {
            var cfg = SpectatorConfig.Instance;
            if (cfg == null || !cfg.Enabled || __instance == null || MainCameraField == null)
                return;

            var mainCamera = MainCameraField.GetValue(__instance) as MainCamera;
            if (mainCamera == null)
                return;

            // 1. Применяем честный поворот в градусах (1.0 = ровно 1 градус)
            Quaternion customRotation = Quaternion.Euler(cfg.RotationX, cfg.RotationY, cfg.RotationZ);
            __instance.transform.rotation = __instance.transform.rotation * customRotation;
            _lastAppliedRotation = customRotation;
            _hasAppliedLastFrame = true;

            // 2. Применяем смещение относительно позиции головы
            Vector3 headPos = mainCamera.position;
            Vector3 worldOffset =
                (__instance.transform.right * cfg.OffsetX) +
                (__instance.transform.up * cfg.OffsetY) +
                (__instance.transform.forward * cfg.OffsetZ);

            __instance.transform.position = headPos + worldOffset;
        }
    }
}
