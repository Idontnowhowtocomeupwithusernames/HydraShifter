using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.References;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraShifterArchetype
    {
        public static BlueprintArchetype Create()
        {
            return ArchetypeConfigurator.New(
                "HydraShifterArchetype",
                "939BDA3A-5713-4889-8182-8C242D68BCD4",
                CharacterClassRefs.ShifterClass)

                .SetLocalizedName("HydraShifter.Name")
                .SetLocalizedDescription("HydraShifter.Description")

// Level 1: Hydra Minor Aspect and Hydra Bite
.SetAddFeatureEntry(1,
    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
        "D4EFC272-3A81-4921-81BF-B0F7C3BBEF39")
        .ToReference<BlueprintFeatureBaseReference>(),

    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
        "4E0FB325-CA3A-462E-9AB6-68550D0B6B7E")
        .ToReference<BlueprintFeatureBaseReference>())


// Hydra Bite progression
.SetAddFeatureEntry(3, ResourcesLibrary.TryGetBlueprint<BlueprintFeature>("C05F5372-AD1D-4745-9F14-E943776CBD37").ToReference<BlueprintFeatureBaseReference>())
.SetAddFeatureEntry(7, ResourcesLibrary.TryGetBlueprint<BlueprintFeature>("31FAD756-21F7-483D-8C5C-AD834D8CF9F5").ToReference<BlueprintFeatureBaseReference>())
.SetAddFeatureEntry(11, ResourcesLibrary.TryGetBlueprint<BlueprintFeature>("B9EF0C09-C089-4017-A6D0-A6839E877835").ToReference<BlueprintFeatureBaseReference>())
.SetAddFeatureEntry(13, ResourcesLibrary.TryGetBlueprint<BlueprintFeature>("312CFC2D-7979-4213-829D-A0D2B3CE8BC9").ToReference<BlueprintFeatureBaseReference>())
.SetAddFeatureEntry(17, ResourcesLibrary.TryGetBlueprint<BlueprintFeature>("0B700189-9A68-4744-9B3D-C5324C97F11B").ToReference<BlueprintFeatureBaseReference>())
.SetAddFeatureEntry(19, ResourcesLibrary.TryGetBlueprint<BlueprintFeature>("FED67FE8-D59F-434E-AA55-272568CDB89A").ToReference<BlueprintFeatureBaseReference>())

// Replace ordinary Shifter's Claws progression
// Level 1: Remove Shifter's Claws and standard Shifter Aspect
.SetRemoveFeaturesEntry(1,
    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
        "08a8cfba6ae34505a64d6ba00225c4d2")
        .ToReference<BlueprintFeatureBaseReference>(),

    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
        "121829d239124685b430f5263031bf83")
        .ToReference<BlueprintFeatureBaseReference>())

// Level 3: Remove Shifter's Claws
.SetRemoveFeaturesEntry(3,
    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
        "f7996c5b51e348fc9277480d9cc0a88c")
        .ToReference<BlueprintFeatureBaseReference>())

// Level 4: Remove Major Form Feature
.SetRemoveFeaturesEntry(4,
    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
        "6e843ca5ae8e41aea17458fb4c16a15d")
        .ToReference<BlueprintFeatureBaseReference>())



                .SetRemoveFeaturesEntry(7,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "19b7335626b3434cbe2af01fb33582ff")
                        .ToReference<BlueprintFeatureBaseReference>())

                .SetRemoveFeaturesEntry(11,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "8d6b338131764a4fb68eaf5b5c6cfe47")
                        .ToReference<BlueprintFeatureBaseReference>())

                .SetRemoveFeaturesEntry(13,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "024b8248f85d412cb7c520a9f746c547")
                        .ToReference<BlueprintFeatureBaseReference>())

                .SetRemoveFeaturesEntry(17,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "76b8314a83ff4825a145ac8f7b59d6e4")
                        .ToReference<BlueprintFeatureBaseReference>())

                .SetRemoveFeaturesEntry(19,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "28991899db1948d9bdd5f958b4add2d8")
                        .ToReference<BlueprintFeatureBaseReference>())
                // Remove standard Shifter Aspect selections
               

                .SetRemoveFeaturesEntry(5,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "121829d239124685b430f5263031bf83")
                        .ToReference<BlueprintFeatureBaseReference>())

                .SetRemoveFeaturesEntry(10,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "121829d239124685b430f5263031bf83")
                        .ToReference<BlueprintFeatureBaseReference>())

                .SetRemoveFeaturesEntry(15,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "121829d239124685b430f5263031bf83")
                        .ToReference<BlueprintFeatureBaseReference>())

                .SetRemoveFeaturesEntry(20,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "121829d239124685b430f5263031bf83")
                        .ToReference<BlueprintFeatureBaseReference>())

                // Remove Chimeric Aspect
                .SetRemoveFeaturesEntry(9,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "b42b4a58facf4d88b0d341f343bd2e42")
                        .ToReference<BlueprintFeatureBaseReference>())

                // Remove Greater Chimeric Aspect
                .SetRemoveFeaturesEntry(14,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "29b6f12ebb17485fa783f6e284bab6b3")
                                        .ToReference<BlueprintFeatureBaseReference>())
                // Remove Final Shifter Aspect
                .SetRemoveFeaturesEntry(20,
                    ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(
                        "5a155f5c3f834a319feab52dc66ee185")
                        .ToReference<BlueprintFeatureBaseReference>())

                .Configure();
        }
        public static void AddBiteProgressionUIGroup()
        {
            var progression = ResourcesLibrary.TryGetBlueprint<BlueprintProgression>(
                "da560d3be3c943d8b1fa23e77dd7efa4");

            if (progression == null)
                throw new System.Exception("Could not find Shifter progression.");

            var group = new UIGroup();

            string[] featureGuids =
            {
        "4E0FB325-CA3A-462E-9AB6-68550D0B6B7E",
        "C05F5372-AD1D-4745-9F14-E943776CBD37",
        "31FAD756-21F7-483D-8C5C-AD834D8CF9F5",
        "B9EF0C09-C089-4017-A6D0-A6839E877835",
        "312CFC2D-7979-4213-829D-A0D2B3CE8BC9",
        "0B700189-9A68-4744-9B3D-C5324C97F11B",
        "FED67FE8-D59F-434E-AA55-272568CDB89A"
    };

            foreach (string guid in featureGuids)
            {
                var feature = ResourcesLibrary.TryGetBlueprint<BlueprintFeature>(guid);

                if (feature == null)
                    throw new System.Exception($"Could not find Hydra Bite progression feature: {guid}");

                group.Features.Add(feature);
            }

            var groups = progression.UIGroups;
            System.Array.Resize(ref groups, groups.Length + 1);
            groups[groups.Length - 1] = group;
            progression.UIGroups = groups;
        }
    }
}
