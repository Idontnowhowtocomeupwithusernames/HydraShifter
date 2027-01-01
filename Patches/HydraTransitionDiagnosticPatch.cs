using HarmonyLib;
using Kingmaker;
using Kingmaker.View;
using Kingmaker.UnitLogic.Parts;
using System;
using System.Reflection;
using UnityEngine;

namespace HydraShifterMod.Systems.Patches
{
    [HarmonyPatch]
    public static class HydraTransitionDiagnosticPatch
    {
        static HydraTransitionDiagnosticPatch()
        {
            Main.Log?.Invoke(
                "[Hydra Transition Diagnostic] Patch class loaded.");
        }

        private static MethodBase TargetMethod()
        {
            Type transitionSettingsType =
                typeof(UnitPartPolymorphTransition).GetNestedType(
                    "TransitionSettings",
                    BindingFlags.NonPublic);

            return transitionSettingsType?.GetMethod(
                "ConvertSettings",
                BindingFlags.Public | BindingFlags.Static);
        }

        [HarmonyPostfix]
        private static void Postfix(
            UnitEntityView __1,
            UnitEntityView __2)
        {
            try
            {
                LogView("OLD", __1);
                LogView("NEW", __2);
            }
            catch (Exception ex)
            {
                Main.Log?.Invoke(
                    $"[Hydra Transition Diagnostic] ERROR: {ex}");
            }
        }

        private static void LogView(string label, UnitEntityView view)
        {
            if (view == null)
                return;

            if (view.EntityData == null)
            {
                Main.Log?.Invoke(
                    $"[Hydra Transition Diagnostic] {label}: EntityData unavailable.");

                return;
            }

            var descriptor = view.EntityData.Descriptor;

            if (descriptor == null)
            {
                Main.Log?.Invoke(
                    $"[Hydra Transition Diagnostic] {label}: Descriptor unavailable.");

                return;
            }

            Main.Log?.Invoke(
                $"[Hydra Transition Diagnostic] {label} VIEW: " +
                $"Name={view.name}, " +
                $"Scale={view.transform.localScale}, " +
                $"OriginalSize={descriptor.OriginalSize}, " +
                $"CurrentSize={descriptor.State.Size}, " +
                $"Corpulence={view.Corpulence}, " +
                $"SizeScale={view.GetSizeScale()}");
            if (view.ParticlesSnapMap != null)
            {
                var bone = view.ParticlesSnapMap["Locator_TorsoCenterFX"];

                if (bone != null && bone.Transform != null)
                {
                    Main.Log?.Invoke(
                        $"[Hydra Transition Diagnostic] {label} TORSO SCALE: " +
                        $"{bone.Transform.lossyScale}");
                }
                else
                {
                    Main.Log?.Invoke(
                        $"[Hydra Transition Diagnostic] {label}: " +
                        "Torso locator or transform unavailable.");
                }
            }
            else
            {
                Main.Log?.Invoke(
                    $"[Hydra Transition Diagnostic] {label}: " +
                    "ParticlesSnapMap unavailable.");
            }
        }
    }
}