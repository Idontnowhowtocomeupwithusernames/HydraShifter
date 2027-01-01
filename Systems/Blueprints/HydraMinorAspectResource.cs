using BlueprintCore.Blueprints.CustomConfigurators;
using BlueprintCore.Blueprints.References;
using Kingmaker.Blueprints;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraMinorAspectResource
    {
        public static BlueprintAbilityResource Create()
        {
            return AbilityResourceConfigurator.New(
                    "HydraMinorAspectResource",
                    "F0B98411-DD17-4974-A7E5-F0B101D8613F")
                .SetMaxAmount(
                    ResourceAmountBuilder.New(3)
                        .IncreaseByLevel(
                            new string[]
                            {
                                CharacterClassRefs.ShifterClass.ToString()
                            },
                            1))
                .Configure();
        }
    }
}