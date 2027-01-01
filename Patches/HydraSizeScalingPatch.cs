using HarmonyLib;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.View;
using System;
using UnityEngine;
using Kingmaker.Enums;



namespace HydraShifterMod.Systems.Patches
{
    [HarmonyPatch(typeof(UnitEntityView), nameof(UnitEntityView.GetSizeScale), new Type[0])]
    public static class HydraSizeScalingPatch
    {
        private const Size HydraModelNativeSize = Size.Medium;
       

        private const string TestBuffGuid =
            "d6a82c317e944f569b128c3f5a1e7042";

        [HarmonyPostfix]
        private static void Postfix(
            UnitEntityView __instance,
            ref float __result)
        {
            if (!__instance.DisableSizeScaling)
                return;

            UnitEntityData unitData =
                __instance.EntityData as UnitEntityData;

            if (unitData == null)
                return;

            var polymorph = unitData.GetActivePolymorph();

            if (polymorph.Component == null)
                return;
            Main.Log?.Invoke(
    $"[Hydra Size Scaling] GetSizeScale called. DisableSizeScaling={__instance.DisableSizeScaling}");

            var fact = polymorph.Runtime.Fact;

            if (fact == null)
                return;

            if (!string.Equals(
                fact.Blueprint.AssetGuidThreadSafe,
                TestBuffGuid,
                StringComparison.OrdinalIgnoreCase))
                return;

            __result *= 0.25f;
            Main.Log?.Invoke(
    $"[Hydra Size Scaling] Applied visual scale: {__result:F3}");
        }
    }
}
