using BlueprintCore.Blueprints.Configurators.UnitLogic.ActivatableAbilities;
using Kingmaker.Blueprints;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Commands.Base;
using UnityEngine;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraMinorAspectAbility
    {
        private const string AbilityGuid =
            "D71791E3-0047-4930-8E66-DEC478D23D46";

        public static BlueprintActivatableAbility Create(
            BlueprintBuff buff,
            BlueprintAbilityResource resource,
            Sprite icon)
        {
            return ActivatableAbilityConfigurator.New(
                    "HydraMinorAspectAbility",
                    AbilityGuid)
                .SetDisplayName("HydraMinorAspect.Name")
                .SetDescription("HydraMinorAspect.Description")
                .SetIcon(icon)
                .SetBuff(buff)
                .SetGroup(ActivatableAbilityGroup.ShifterAspect)
                .SetWeightInGroup(1)
                .SetIsOnByDefault(false)
                .SetDeactivateIfCombatEnded(false)
                .SetDeactivateAfterFirstRound(false)
                .SetDeactivateImmediately(true)
                .SetIsTargeted(false)
                .SetDeactivateIfOwnerDisabled(false)
                .SetDeactivateIfOwnerUnconscious(false)
                .SetOnlyInCombat(false)
                .SetDoNotTurnOffOnRest(true)
                .SetActionBarAutoFillIgnored(false)
                .SetIsRuntimeOnly(false)
                .SetHiddenInUI(false)
                .SetActivationType(AbilityActivationType.WithUnitCommand)
                .SetActivateWithUnitCommand(UnitCommand.CommandType.Swift)
                .AddActivatableAbilityResourceLogic(
                    requiredResource: resource,
                    spendType: ActivatableAbilityResourceLogic.ResourceSpendType.OncePerMinute)
                .Configure();
        }
    }
}