
using BlueprintCore.Blueprints.Configurators.UnitLogic.Buffs;
using BlueprintCore.Blueprints.CustomConfigurators.UnitLogic.Buffs;
using BlueprintCore.Utils.Types;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.Blueprints.Classes;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraMinorAspectBuff
    {
        public static BlueprintBuff Create(
            BlueprintFeature level5Container,
            BlueprintFeature level15Defence)
        {
            var naturalArmor = ContextRankConfigs.ClassLevel(
                    new string[]
                    {
                        "a406d6ebea5c46bba3160246be03e96f"
                    },
                    type: AbilityRankType.DamageDice)
                .WithCustomProgression(
                    (4, 1),
                    (9, 2),
                    (14, 3),
                    (19, 4),
                    (20, 5));

            var attackOfOpportunityRank = ContextRankConfigs.ClassLevel(
                    new string[]
                    {
                        "a406d6ebea5c46bba3160246be03e96f"
                    },
                    type: AbilityRankType.Default)
                .WithCustomProgression(
                    (4, 1),
                    (9, 2),
                    (14, 3),
                    (19, 5),
                    (20, 7));

            return BuffConfigurator.New(
                    "HydraMinorAspectBuff",
                    "4F4B8D01-39D6-4C1D-9B3E-9C5D6AB987C8")

                // Natural armour progression
                .AddContextRankConfig(naturalArmor)
                .AddContextStatBonus(
                    StatType.AC,
                    ContextValues.Rank(AbilityRankType.DamageDice),
                    ModifierDescriptor.NaturalArmor,
                    multiplier: 1)

                // Additional attacks of opportunity
                .AddContextRankConfig(attackOfOpportunityRank)
                .AddContextStatBonus(
                    StatType.AttackOfOpportunityCount,
                    ContextValues.Rank(AbilityRankType.Default),
                    multiplier: 1)

                // Level 5 defensive feature
                .AddFeatureOnClassLevel(
                    clazz: "a406d6ebea5c46bba3160246be03e96f",
                    feature: level5Container,
                    level: 5,
                    beforeThisLevel: false)

                // Level 15 defensive upgrade
                .AddFeatureOnClassLevel(
                    clazz: "a406d6ebea5c46bba3160246be03e96f",
                    feature: level15Defence,
                    level: 15,
                    beforeThisLevel: false)
                .Configure();
        }
    }
}
