
using BlueprintCore.Blueprints.Configurators.UnitLogic.ActivatableAbilities;
using Kingmaker.Blueprints;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Commands.Base;
using UnityEngine;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraBiteAbility
    {
        // Level 1
        private const string AbilityGuid =
            "0334A7EE-94AC-4B69-A255-3C77EE2A33CB";

        // Level 3
        private const string AbilityLevel3Guid =
            "A19D4E72-6B83-4C5F-9D21-8E3A7B5C0F62";

        // Level 7
        private const string AbilityLevel7Guid =
            "B28E5F63-7C94-4D60-AE32-9F4B8C6D1A73";

        // Level 11
        private const string AbilityLevel11Guid =
            "C39F6074-8DA5-4E71-BF43-A05C9D7E2B84";

        // Level 13
        private const string AbilityLevel13Guid =
            "D4A07185-9EB6-4F82-C054-B16DAE8F3C95";

        // Level 17
        private const string AbilityLevel17Guid =
            "E5B18296-AFC7-4093-D165-C27EBF904DA6";

        // Level 19
        private const string AbilityLevel19Guid =
            "F6C293A7-B0D8-41A4-E276-D38FC0A15EB7";


        // Shared ability creation
        private static BlueprintActivatableAbility CreateAbility(
            string name,
            string guid,
            BlueprintBuff buff,
            Sprite icon)
        {
            return ActivatableAbilityConfigurator.New(name, guid)
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetBuff(buff)
                .SetGroup(ActivatableAbilityGroup.None)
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
                .SetActivateOnUnitAction(AbilityActivateOnUnitActionType.Attack)
                .Configure();
        }


        // Level 1
        public static BlueprintActivatableAbility Create(
            BlueprintBuff buff,
            Sprite icon)
        {
            return CreateAbility(
                "HydraShifterBiteAbility",
                AbilityGuid,
                buff,
                icon);
        }


        // Level 3
        public static BlueprintActivatableAbility CreateLevel3(
            BlueprintBuff buff,
            Sprite icon)
        {
            return CreateAbility(
                "HydraShifterBiteAbilityLevel3",
                AbilityLevel3Guid,
                buff,
                icon);
        }


        // Level 7
        public static BlueprintActivatableAbility CreateLevel7(
            BlueprintBuff buff,
            Sprite icon)
        {
            return CreateAbility(
                "HydraShifterBiteAbilityLevel7",
                AbilityLevel7Guid,
                buff,
                icon);
        }


        // Level 11
        public static BlueprintActivatableAbility CreateLevel11(
            BlueprintBuff buff,
            Sprite icon)
        {
            return CreateAbility(
                "HydraShifterBiteAbilityLevel11",
                AbilityLevel11Guid,
                buff,
                icon);
        }


        // Level 13
        public static BlueprintActivatableAbility CreateLevel13(
            BlueprintBuff buff,
            Sprite icon)
        {
            return CreateAbility(
                "HydraShifterBiteAbilityLevel13",
                AbilityLevel13Guid,
                buff,
                icon);
        }


        // Level 17
        public static BlueprintActivatableAbility CreateLevel17(
            BlueprintBuff buff,
            Sprite icon)
        {
            return CreateAbility(
                "HydraShifterBiteAbilityLevel17",
                AbilityLevel17Guid,
                buff,
                icon);
        }


        // Level 19
        public static BlueprintActivatableAbility CreateLevel19(
            BlueprintBuff buff,
            Sprite icon)
        {
            return CreateAbility(
                "HydraShifterBiteAbilityLevel19",
                AbilityLevel19Guid,
                buff,
                icon);
        }
    }
}
