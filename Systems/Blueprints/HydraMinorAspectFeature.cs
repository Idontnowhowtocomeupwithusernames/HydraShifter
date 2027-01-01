
using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Utils;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.FactLogic;
using System.Collections.Generic;
using Kingmaker.Blueprints.JsonSystem;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraMinorAspectFeature
    {
        // Main Minor Aspect feature
        public static BlueprintFeature Create(
            BlueprintActivatableAbility ability,
            BlueprintAbilityResource resource,
            UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                    "HydraMinorAspect",
                    "D4EFC272-3A81-4921-81BF-B0F7C3BBEF39")
                .SetDisplayName("HydraMinorAspect.Name")
                .SetDescription("HydraMinorAspect.Description")
                .SetIcon(icon)
                .SetIsClassFeature()
                .SetHideInUI(false)
                .SetHideInCharacterSheetAndLevelUp(false)
                .SetRanks(1)
                .AddFacts(new List<Blueprint<BlueprintUnitFactReference>>
                {
                    ability
                })
                .AddAbilityResources(resource: resource)
                .Configure();
        }

        // Level 5 defensive feature
        public static BlueprintFeature CreateLevel5Defence()
        {
            return FeatureConfigurator.New(
                    "HydraMinorAspectLevel5Defence",
                    "A12F7B3C9D6E4F208B5A1C3D7E9F6021")
                .SetDisplayName("HydraMinorAspect.Name")
                .SetDescription("HydraMinorAspect.Description")
                .SetIsClassFeature()
                .AddConditionImmunity(UnitCondition.LoseDexterityToAC)
                .AddCondition(UnitCondition.AttackOfOpportunityBeforeInitiative)
                .Configure();
        }

        // Level 15 defensive feature
        public static BlueprintFeature CreateLevel15Defence()
        {
            return FeatureConfigurator.New(
                    "HydraMinorAspectLevel15Defence",
                    "B73E9C2D5A614F809C3B7D2E6A1F5048")
                .SetDisplayName("HydraMinorAspect.Name")
                .SetDescription("HydraMinorAspect.Description")
                .SetIsClassFeature()
                .AddConditionImmunity(UnitCondition.LoseDexterityToAC)
                .AddCondition(UnitCondition.AttackOfOpportunityBeforeInitiative)
                .AddMechanicsFeature(
                    AddMechanicsFeature.MechanicsFeatureType.CannotBeFlanked)
                .AddCondition(UnitCondition.ImmuneToAttackOfOpportunity)
                .Configure();
        }

        // Container for the level 5 defensive feature
        public static BlueprintFeature CreateLevel5Container(
            BlueprintFeature level5Defence)
        {
            return FeatureConfigurator.New(
                    "HydraMinorAspectLevel5Container",
                    "C84A2D6F1B934E70A5C8D3F9E2B64107")
                .SetDisplayName("HydraMinorAspect.Name")
                .SetDescription("HydraMinorAspect.Description")
                .SetIsClassFeature()
                .AddFeatureOnClassLevel(
                    clazz: "a406d6ebea5c46bba3160246be03e96f",
                    feature: level5Defence,
                    level: 15,
                    beforeThisLevel: true)
                .Configure();
        }
    }
}
