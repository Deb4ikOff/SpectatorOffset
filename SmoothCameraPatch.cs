using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpectatorOffset
{
    [HarmonyPatch(typeof(SmoothCamera))]
    public static class SmoothCameraPatch
    {
        private static Quaternion _lastAppliedRotation = Quaternion.identity;
        private static Vector3 _lastAppliedWorldOffset = Vector3.zero;
        private static Vector3 _lastFinalPosition = Vector3.zero;
        private static Quaternion _lastFinalRotation = Quaternion.identity;
        private static bool _hasAppliedLastFrame = false;

        private static int _lastSceneHandle = -1;
        private static float _cachedEyeHeight = 1.65f;

        [HarmonyPatch("LateUpdate")]
        [HarmonyPrefix]
        public static void LateUpdatePrefix(SmoothCamera __instance)
        {
            if (__instance == null || !_hasAppliedLastFrame)
                return;

            if (0.0001f > Vector3.SqrMagnitude(__instance.transform.position - _lastFinalPosition))
            {
                __instance.transform.position -= _lastAppliedWorldOffset;
            }

            if (0.1f > Quaternion.Angle(__instance.transform.rotation, _lastFinalRotation))
            {
                __instance.transform.rotation = __instance.transform.rotation * Quaternion.Inverse(_lastAppliedRotation);
            }

            _hasAppliedLastFrame = false;
        }

        [HarmonyPatch("LateUpdate")]
        [HarmonyPostfix]
        public static void LateUpdatePostfix(SmoothCamera __instance)
        {
            var cfg = SpectatorConfig.Instance;
            if (cfg == null || !cfg.Enabled || __instance == null)
                return;

            int currentScene = SceneManager.GetActiveScene().handle;
            if (currentScene != _lastSceneHandle)
            {
                _lastSceneHandle = currentScene;
                _cachedEyeHeight = GetPlayerEyeHeight();
            }

            bool isReplayFloorCamera = 0.5f > __instance.transform.position.y;

            // Применяем поворот только во время живой игры (в реплее горизонт оставляем ровным)
            Quaternion customRotation = isReplayFloorCamera
                ? Quaternion.identity
                : Quaternion.Euler(cfg.RotationX, cfg.RotationY, cfg.RotationZ);

            __instance.transform.rotation = __instance.transform.rotation * customRotation;

            // Считаем смещение позиции в локальных координатах камеры
            Vector3 worldOffset =
                (__instance.transform.right * cfg.OffsetX) +
                (__instance.transform.up * cfg.OffsetY) +
                (__instance.transform.forward * cfg.OffsetZ);

            // В реплее поднимаем камеру на высоту глаз из настроек игрока
            if (isReplayFloorCamera)
            {
                worldOffset.y += _cachedEyeHeight;
            }

            __instance.transform.position += worldOffset;

            _lastAppliedRotation = customRotation;
            _lastAppliedWorldOffset = worldOffset;
            _lastFinalPosition = __instance.transform.position;
            _lastFinalRotation = __instance.transform.rotation;
            _hasAppliedLastFrame = true;
        }

        private static float GetPlayerEyeHeight()
        {
            try
            {
                Type dataModelType = null;
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    dataModelType = asm.GetType("PlayerDataModel");
                    if (dataModelType != null)
                        break;
                }

                if (dataModelType != null)
                {
                    var dataModel = UnityEngine.Object.FindObjectOfType(dataModelType);
                    if (dataModel != null)
                    {
                        var playerDataProp = dataModelType.GetProperty("playerData", BindingFlags.Public | BindingFlags.Instance);
                        var playerData = playerDataProp?.GetValue(dataModel);

                        if (playerData != null)
                        {
                            var settingsProp = playerData.GetType().GetProperty("playerSpecificSettings", BindingFlags.Public | BindingFlags.Instance);
                            var settings = settingsProp?.GetValue(playerData);

                            if (settings != null)
                            {
                                var heightProp = settings.GetType().GetProperty("playerHeight", BindingFlags.Public | BindingFlags.Instance);
                                if (heightProp != null)
                                {
                                    float height = (float)heightProp.GetValue(settings);
                                    if (height > 0.5f && 3.0f > height)
                                    {
                                        return height - 0.1f;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return 1.65f;
        }
    }
}
