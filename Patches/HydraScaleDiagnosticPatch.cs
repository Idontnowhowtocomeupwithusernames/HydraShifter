using HarmonyLib;
using Kingmaker.View;

namespace HydraShifterMod.Systems.Patches
{
    [HarmonyPatch(
        typeof(UnitEntityView),
        nameof(UnitEntityView.UpdateScaleImmediately),
        new System.Type[0])]
    public static class HydraScaleDiagnosticPatch
    {
        [HarmonyPostfix]
        private static void Postfix(UnitEntityView __instance)
        {
            Main.Log?.Invoke(
                $"[Hydra Scale Diagnostic] " +
                $"UpdateScaleImmediately: " +
                $"Transform={__instance.transform.localScale}, " +
                $"DisableSizeScaling={__instance.DisableSizeScaling}, " +
                $"DoNotAdjustScale={__instance.DoNotAdjustScale}");
        }
    }
}