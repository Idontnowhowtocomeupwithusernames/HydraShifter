
using System;
using HarmonyLib;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.View;

namespace HydraShifterMod.Systems.Patches
{
    [HarmonyPatch(typeof(UnitEntityView), nameof(UnitEntityView.DoLateUpdate))]
    public static class HydraPostTransitionScalingPatch
    {
        private const string TestBuffGuid =
            "d6a82c317e944f569b128c3f5a1e7042";

        [HarmonyPostfix]
        private static void Postfix(UnitEntityView __instance)
        {
            if (__instance == null)
                return;

            // Don't interfere with the transformation animation.
            if (__instance.DoNotAdjustScale)
                return;

            UnitEntityData unitData =
                __instance.EntityData as UnitEntityData;

            if (unitData == null)
                return;

            var polymorph = unitData.GetActivePolymorph();

            if (polymorph.Component == null)
                return;

            var fact = polymorph.Runtime.Fact;

            if (fact == null)
                return;

            if (!string.Equals(
                fact.Blueprint.AssetGuidThreadSafe,
                TestBuffGuid,
                StringComparison.OrdinalIgnoreCase))
                return;

            // Reapply the requested visual scale.
            __instance.UpdateScaleImmediately();
        }
    }
}
