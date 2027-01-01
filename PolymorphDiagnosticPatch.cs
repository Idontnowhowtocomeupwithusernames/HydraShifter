
using HarmonyLib;
using Kingmaker.EntitySystem;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.UnitLogic.Buffs;
using Kingmaker.View;
using Kingmaker.Visual.CharacterSystem;
using UnityEngine;
using Kingmaker.UnitLogic.Parts;
using System.Reflection;

namespace HydraShifterMod
{
    [HarmonyPatch(typeof(Polymorph), nameof(Polymorph.CreatePolymorphView))]
    public static class PolymorphDiagnosticPatch
    {
        [HarmonyPrefix]
        public static void Prefix(Polymorph __instance)
        {
            Main.Log?.Invoke(
                "[Hydra Diagnostic] CREATE POLYMORPH VIEW ENTERED");
        }

        [HarmonyPostfix]
        public static void Postfix(
            Polymorph __instance,
            UnitEntityView __result)
        {
            if (__result == null)
            {
                Main.Log?.Invoke(
                    "[Hydra Diagnostic] CreatePolymorphView returned NULL.");
                return;
            }

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] CreatePolymorphView returned: {__result.name}");

            Renderer[] renderers =
                __result.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer renderer in renderers)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] Renderer immediately after creation: " +
                    $"{renderer.name}, Enabled={renderer.enabled}");
            }
        }

        [HarmonyFinalizer]
        public static System.Exception Finalizer(
            System.Exception __exception)
        {
            if (__exception != null)
            {
                Main.Log?.Invoke(
                    "[Hydra Diagnostic] CreatePolymorphView EXCEPTION: " +
                    __exception);
            }
            else
            {
                Main.Log?.Invoke(
                    "[Hydra Diagnostic] CreatePolymorphView completed without exception.");
            }

            return __exception;
        }
    }

    [HarmonyPatch(typeof(EntityDataBase), nameof(EntityDataBase.AttachView))]
    public static class EntityDataBaseAttachViewDiagnosticPatch
    {
        [HarmonyPrefix]
        public static void Prefix(EntityViewBase view)
        {
            if (view == null || !view.name.Contains("Hydra"))
                return;

            Renderer[] renderers =
                view.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer renderer in renderers)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] BEFORE AttachView: " +
                    $"{renderer.name}, Enabled={renderer.enabled}");
            }
        }

        [HarmonyPostfix]
        public static void Postfix(
            EntityDataBase __instance,
            EntityViewBase view)
        {
            if (view == null || !view.name.Contains("Hydra"))
                return;

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] AttachView: Received={view.name}");

            UnitEntityView unitView = view as UnitEntityView;

            if (unitView == null)
            {
                Main.Log?.Invoke(
                    "[Hydra Diagnostic] Not a UnitEntityView!");
                return;
            }

            // Visibility diagnostics
            Main.Log?.Invoke(
                $"[Hydra Diagnostic] IsVisible: {unitView.IsVisible}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] IsViewActive: {unitView.EntityData.IsViewActive}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Fader exists: {unitView.Fader != null}");

            if (unitView.Fader != null)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] Fader.Visible: {unitView.Fader.Visible}");

                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] Fader.RenderersActivated: {unitView.Fader.RenderersActivated}");

                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] Fader.FaderInitialized: {unitView.Fader.FaderInitialized}");
            }

            Character character =
                unitView.GetComponentInChildren<Character>();

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Hydra Character found: {character != null}");

            if (character != null)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] Hydra BakedCharacter assigned: " +
                    $"{character.BakedCharacter != null}");
            }

            Animator animator =
                unitView.GetComponentInChildren<Animator>();

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Hydra Animator found: {animator != null}");

            Renderer[] renderers =
                unitView.GetComponentsInChildren<Renderer>(true);

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Hydra Renderer count: {renderers.Length}");

            foreach (Renderer renderer in renderers)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] Renderer: {renderer.name}, " +
                    $"Enabled={renderer.enabled}, " +
                    $"Active={renderer.gameObject.activeInHierarchy}");

                if (renderer is SkinnedMeshRenderer skinned)
                {
                    Main.Log?.Invoke(
                        $"[Hydra Diagnostic] Hydra Mesh: " +
                        $"{(skinned.sharedMesh != null ? skinned.sharedMesh.name : "NULL")}");

                    Main.Log?.Invoke(
                        $"[Hydra Diagnostic] Hydra RootBone: " +
                        $"{(skinned.rootBone != null ? skinned.rootBone.name : "NULL")}");

                    Main.Log?.Invoke(
                        $"[Hydra Diagnostic] Hydra Bone Count: " +
                        $"{skinned.bones.Length}");

                    Main.Log?.Invoke(
                        $"[Hydra Diagnostic] ForceRenderingOff: " +
                        $"{skinned.forceRenderingOff}");
                }
            }
        }
    }

    [HarmonyPatch(typeof(UnitPartPolymorphTransition), "StartTransition")]
    public static class HydraTransitionStartPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            UnitPartPolymorphTransition __instance,
            Polymorph.VisualTransitionSettings settings,
            UnitEntityView oldView,
            UnitEntityView newView)
        {
            Main.Log?.Invoke(
                "[Hydra Diagnostic] TRANSITION STARTED");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Old view: " +
                $"{(oldView != null ? oldView.name : "NULL")}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] New view: " +
                $"{(newView != null ? newView.name : "NULL")}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Old view active: " +
                $"{(oldView != null && oldView.gameObject.activeSelf)}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] New view active: " +
                $"{(newView != null && newView.gameObject.activeSelf)}");
        }
    }

    [HarmonyPatch(typeof(UnitPartPolymorphTransition), "PrepareOldView")]
    public static class HydraPrepareOldViewPatch
    {
        [HarmonyPrefix]
        public static void Prefix(
            UnitEntityView view,
            float destructionTime)
        {
            Main.Log?.Invoke(
                "[Hydra Diagnostic] PREPARE OLD VIEW CALLED");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] View: " +
                $"{(view != null ? view.name : "NULL")}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Destruction time: {destructionTime}");
        }
    }

    [HarmonyPatch(typeof(UnitPartPolymorphTransition), "DestroyView")]
    public static class HydraDestroyViewPatch
    {
        [HarmonyPrefix]
        public static void Prefix(
            UnitEntityView view,
            float destructionTime)
        {
            Main.Log?.Invoke(
                "[Hydra Diagnostic] DESTROY VIEW CALLED");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] View: " +
                $"{(view != null ? view.name : "NULL")}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Destruction time: {destructionTime}");
        }
    }

    [HarmonyPatch(typeof(Polymorph), "OnActivate")]
    public static class HydraPolymorphActivatePatch
    {
        [HarmonyPrefix]
        public static void Prefix(Polymorph __instance)
        {
            UnitEntityData owner = GetOwner(__instance);
            var type = __instance.GetType();

            var prefabField = type.GetField(
                "m_Prefab",
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic);

            var femalePrefabField = type.GetField(
                "m_PrefabFemale",
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic);

            var prefab = prefabField?.GetValue(__instance);
            var femalePrefab = femalePrefabField?.GetValue(__instance);

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] m_Prefab null: {prefab == null}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] m_PrefabFemale null: {femalePrefab == null}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] m_Prefab value: {prefab}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] m_PrefabFemale value: {femalePrefab}");

            Main.Log?.Invoke(
                "[Hydra Diagnostic] POLYMORPH ON ACTIVATE");

            if (owner == null)
            {
                Main.Log?.Invoke(
                    "[Hydra Diagnostic] Could not retrieve Owner!");
                return;
            }

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] IsPolymorphed BEFORE activation: " +
                $"{owner.Body.IsPolymorphed}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Owner view: " +
                $"{(owner.View != null ? owner.View.name : "NULL")}");
        }

        internal static UnitEntityData GetOwner(Polymorph instance)
        {
            System.Type type = instance.GetType();

            while (type != null)
            {
                PropertyInfo property = type.GetProperty(
                    "Owner",
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly);

                if (property != null)
                {
                    return property.GetValue(instance) as UnitEntityData;
                }

                type = type.BaseType;
            }

            return null;
        }

        internal static PolymorphData GetData(Polymorph instance)
        {
            System.Type type = instance.GetType();

            while (type != null)
            {
                PropertyInfo property = type.GetProperty(
                    "Data",
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly);

                if (property != null)
                {
                    return property.GetValue(instance) as PolymorphData;
                }

                type = type.BaseType;
            }

            return null;
        }
    }

    [HarmonyPatch(typeof(Polymorph), "TryReplaceView")]
    public static class HydraTryReplaceViewPatch
    {
        [HarmonyPrefix]
        public static void Prefix(Polymorph __instance)
        {
            UnitEntityData owner =
                HydraPolymorphActivatePatch.GetOwner(__instance);

            Main.Log?.Invoke(
                "[Hydra Diagnostic] TRY REPLACE VIEW CALLED");

            if (owner == null)
            {
                Main.Log?.Invoke(
                    "[Hydra Diagnostic] Could not retrieve Owner!");
                return;
            }

            // Original view visibility, before replacement.
            Main.Log?.Invoke(
                $"[Hydra Diagnostic] OLD VIEW IsVisible: " +
                $"{(owner.View != null ? owner.View.IsVisible.ToString() : "NO VIEW")}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] OLD VIEW IsActive: " +
                $"{(owner.View != null ? owner.View.gameObject.activeInHierarchy.ToString() : "NO VIEW")}");

            PolymorphData data =
                HydraPolymorphActivatePatch.GetData(__instance);

            GameObject replacement =
                data != null ? data.ViewReplacement : null;

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] GetData returned null: {data == null}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] IsPolymorphed: " +
                $"{owner.Body.IsPolymorphed}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Owner view: " +
                $"{(owner.View != null ? owner.View.name : "NULL")}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] ViewReplacement is null: " +
                $"{replacement == null}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] ViewReplacement object: " +
                $"{(replacement != null ? replacement.name : "NULL")}");
        }
    }
}
