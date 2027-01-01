
using HarmonyLib;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.View;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Kingmaker.Enums;

namespace HydraShifterMod.Systems.Patches
{
    [HarmonyPatch]
    public static class HydraLateUpdateDiagnosticPatch
    {
        private const string TestBuffGuid =
            "d6a82c317e944f569b128c3f5a1e7042";

        private class ScaleSnapshot
        {
            public Vector3 Scale;
            public Size OriginalSize;
            public Size StateSize;
            public float SizeScale;
            public bool DisableSizeScaling;
            public bool DoNotAdjustScale;
        }

        private static readonly Dictionary<int, ScaleSnapshot> LastLogged =
            new Dictionary<int, ScaleSnapshot>();

        private static MethodBase TargetMethod()
        {
            return typeof(UnitEntityView).GetMethod(
                "DoLateUpdate",
                BindingFlags.Public | BindingFlags.Instance);
        }

        [HarmonyPostfix]
        private static void Postfix(UnitEntityView __instance)
        {
            try
            {
                if (__instance == null || __instance.EntityData == null)
                    return;

                UnitEntityData unitData = __instance.EntityData;

                bool hasHydraTestBuff = false;

                foreach (var buff in unitData.Buffs)
                {
                    if (string.Equals(
                        buff.Blueprint.AssetGuidThreadSafe,
                        TestBuffGuid,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        hasHydraTestBuff = true;
                        break;
                    }
                }

                if (!hasHydraTestBuff)
                    return;

                var descriptor = unitData.Descriptor;

                ScaleSnapshot current = new ScaleSnapshot
                {
                    Scale = __instance.transform.localScale,
                    OriginalSize = descriptor.OriginalSize,
                    StateSize = descriptor.State.Size,
                    SizeScale = __instance.GetSizeScale(),
                    DisableSizeScaling = __instance.DisableSizeScaling,
                    DoNotAdjustScale = __instance.DoNotAdjustScale

                };
                if (__instance.DoNotAdjustScale)
                {
                    Main.Log?.Invoke(
                        $"[Hydra Transition Diagnostic] " +
                        $"DoNotAdjustScale is still TRUE. " +
                        $"Transform={__instance.transform.localScale}");
                }
                else
                {
                    Main.Log?.Invoke(
                        $"[Hydra Transition Diagnostic] " +
                        $"DoNotAdjustScale is FALSE. " +
                        $"Transform={__instance.transform.localScale}");
                }

                int viewId = __instance.GetInstanceID();

                if (LastLogged.TryGetValue(viewId, out ScaleSnapshot previous))
                {
                    if (current.Scale == previous.Scale &&
                        current.OriginalSize == previous.OriginalSize &&
                        current.StateSize == previous.StateSize &&
                        Mathf.Approximately(current.SizeScale, previous.SizeScale) &&
                        current.DisableSizeScaling == previous.DisableSizeScaling &&
                        current.DoNotAdjustScale == previous.DoNotAdjustScale)
                    {
                        return;
                    }
                }

                LastLogged[viewId] = current;

                Main.Log?.Invoke(
                    "[Hydra Scaling] " +
                    $"Unit={unitData.CharacterName}, " +
                    $"Scale={current.Scale}, " +
                    $"OriginalSize={current.OriginalSize}, " +
                    $"StateSize={current.StateSize}, " +
                    $"SizeScale={current.SizeScale:F3}, " +
                    $"DisableSizeScaling={current.DisableSizeScaling}, " +
                    $"DoNotAdjustScale={current.DoNotAdjustScale}");
            }
            catch (Exception ex)
            {
                Main.Log?.Invoke(
                    $"[Hydra Scaling] ERROR: {ex.Message}");
            }
        }
    }
}
