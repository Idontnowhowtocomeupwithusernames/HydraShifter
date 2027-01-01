
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.View;
using Kingmaker.Visual.CharacterSystem;
using UnityEngine;
using TabletopTweaks.Core.NewUnitParts;

namespace HydraShifterMod
{
    public class HydraViewDiagnostic : UnitBuffComponentDelegate
    {
        protected override void OnActivate()
        {
            base.OnActivate();
            LogView("OnActivate");
        }

        protected override void OnViewDidAttach()
        {
            base.OnViewDidAttach();
            LogView("OnViewDidAttach");
        }

        protected override void OnViewWillDetach()
        {
            LogView("OnViewWillDetach");
            base.OnViewWillDetach();
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            LogView("OnDeactivate");
        }

        private void LogSizeAdjustment()
        {
            var sizeAdjustment = Owner.Get<UnitPartBaseSizeAdjustment>();

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Size adjustment part exists: {sizeAdjustment != null}");

            if (sizeAdjustment != null)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] Size adjustment delta: {sizeAdjustment.currentSizeDelta}");
            }

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Original size: {Owner.OriginalSize}, " +
                $"State size: {Owner.State.Size}");
        }

        private void LogView(string eventName)
        {
            if (Owner == null)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] {eventName}: Owner is null");
                return;
            }

            if (Owner.View == null)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] {eventName}: View is null");
                return;
            }

            UnitEntityView view = Owner.View;

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] HoldingState is null: {Owner.HoldingState == null}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Current view: {view.name}");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] {eventName}: " +
                $"View={view.name}, " +
                $"DisableSizeScaling={view.DisableSizeScaling}, " +
                $"OriginalScale={view.OriginalScale}, " +
                $"CurrentScale={view.transform.localScale}");

            // Check the Tabletop Tweaks size adjustment.
            LogSizeAdjustment();

            Character character = view.GetComponentInChildren<Character>();

            if (character == null)
            {
                Main.Log?.Invoke(
                    "[Hydra Diagnostic] Character component: NOT FOUND");
                return;
            }

            Main.Log?.Invoke(
                "[Hydra Diagnostic] Character component: FOUND");

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] BakedCharacter assigned: " +
                $"{(character.BakedCharacter != null)}");

            Animator animator = view.GetComponentInChildren<Animator>();

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Animator found: {animator != null}");

            Renderer[] renderers =
                view.GetComponentsInChildren<Renderer>();

            Main.Log?.Invoke(
                $"[Hydra Diagnostic] Renderer count: {renderers.Length}");

            foreach (Renderer renderer in renderers)
            {
                Main.Log?.Invoke(
                    $"[Hydra Diagnostic] Renderer: " +
                    $"{renderer.name}, " +
                    $"Type={renderer.GetType().Name}, " +
                    $"Enabled={renderer.enabled}");
            }
        }
    }
}
