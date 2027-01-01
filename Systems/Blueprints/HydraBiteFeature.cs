using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.FactLogic;


namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraBiteFeature
    {
        public static BlueprintFeature Create(
        BlueprintActivatableAbility ability,
        UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteFeatureLevel1",
                "ACB15054-A921-45DC-B450-C170502D22CD")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
               .SetHideInUI(true)
               .SetHideInCharacterSheetAndLevelUp(true)
               .SetRanks(1)
                .SetIsClassFeature()
               .AddComponent<AddFacts>(component =>
               {
                   var field = typeof(AddFacts).GetField(
                       "m_Facts",
                       System.Reflection.BindingFlags.Instance |
                       System.Reflection.BindingFlags.NonPublic);

                   field.SetValue(component, new[]
                   {
        ability.ToReference<BlueprintUnitFactReference>()
    });
               })
                .Configure();
        }
        public static BlueprintFeature CreateLevel3(
    BlueprintActivatableAbility ability,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteFeatureLevel3",
                "66E35677-EC13-4769-B9EB-683F25ECC143")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetHideInUI(true)
                .SetHideInCharacterSheetAndLevelUp(true)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFacts>(component =>
                {
                    var field = typeof(AddFacts).GetField(
                        "m_Facts",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic);

                    field.SetValue(component, new[]
                    {
                ability.ToReference<BlueprintUnitFactReference>()
                    });
                })
                .Configure();
        }
        public static BlueprintFeature CreateLevel7(
    BlueprintActivatableAbility ability,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteFeatureLevel7",
                "C39EC288-061C-46C6-9309-568BE97998B7")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetHideInUI(true)
                .SetHideInCharacterSheetAndLevelUp(true)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFacts>(component =>
                {
                    var field = typeof(AddFacts).GetField(
                        "m_Facts",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic);

                    field.SetValue(component, new[]
                    {
                ability.ToReference<BlueprintUnitFactReference>()
                    });
                })
                .Configure();
        }
        public static BlueprintFeature CreateLevel11(
    BlueprintActivatableAbility ability,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteFeatureLevel11",
                "AC36A28F-D549-44BD-98C5-CD99F7BED93C")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetHideInUI(true)
                .SetHideInCharacterSheetAndLevelUp(true)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFacts>(component =>
                {
                    var field = typeof(AddFacts).GetField(
                        "m_Facts",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic);

                    field.SetValue(component, new[]
                    {
                ability.ToReference<BlueprintUnitFactReference>()
                    });
                })
                .Configure();
        }
        public static BlueprintFeature CreateLevel13(
    BlueprintActivatableAbility ability,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteFeatureLevel13",
                "D580A408-7863-43C9-A1C2-4CA8F1B461D1")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetHideInUI(true)
                .SetHideInCharacterSheetAndLevelUp(true)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFacts>(component =>
                {
                    var field = typeof(AddFacts).GetField(
                        "m_Facts",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic);

                    field.SetValue(component, new[]
                    {
                ability.ToReference<BlueprintUnitFactReference>()
                    });
                })
                .Configure();
        }
        public static BlueprintFeature CreateLevel17(
    BlueprintActivatableAbility ability,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteFeatureLevel17",
                "301A9ACA-C62C-444E-8692-815E4C493170")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetHideInUI(true)
                .SetHideInCharacterSheetAndLevelUp(true)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFacts>(component =>
                {
                    var field = typeof(AddFacts).GetField(
                        "m_Facts",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic);

                    field.SetValue(component, new[]
                    {
                ability.ToReference<BlueprintUnitFactReference>()
                    });
                })
                .Configure();
        }
        public static BlueprintFeature CreateLevel19(
    BlueprintActivatableAbility ability,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteFeatureLevel19",
                "24E2308E-B103-4164-B005-BC7DB2B782F6")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetHideInUI(true)
                .SetHideInCharacterSheetAndLevelUp(true)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFacts>(component =>
                {
                    var field = typeof(AddFacts).GetField(
                        "m_Facts",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic);

                    field.SetValue(component, new[]
                    {
                ability.ToReference<BlueprintUnitFactReference>()
                    });
                })
                .Configure();
        }
        public static BlueprintFeature CreateProgressionLevel1(
       BlueprintFeature featureLevel1,
       UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteProgressionLevel1",
                "4E0FB325-CA3A-462E-9AB6-68550D0B6B7E")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFeatureOnClassLevel>(component =>
                {
                    var flags = System.Reflection.BindingFlags.Instance |
                                System.Reflection.BindingFlags.NonPublic |
                                System.Reflection.BindingFlags.Public;

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Class", flags)
                        .SetValue(component,
                            ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>(
                                "a406d6ebea5c46bba3160246be03e96f")
                            .ToReference<BlueprintCharacterClassReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Feature", flags)
                        .SetValue(component,
                            featureLevel1.ToReference<BlueprintFeatureReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("Level", flags)
                        .SetValue(component, 3);

                    typeof(AddFeatureOnClassLevel)
                        .GetField("BeforeThisLevel", flags)
                        .SetValue(component, true);
                })
                .Configure();
        }
        public static BlueprintFeature CreateProgressionLevel3(
    BlueprintFeature featureLevel3,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteProgressionLevel3",
                "C05F5372-AD1D-4745-9F14-E943776CBD37")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFeatureOnClassLevel>(component =>
                {
                    var flags = System.Reflection.BindingFlags.Instance |
                                System.Reflection.BindingFlags.NonPublic |
                                System.Reflection.BindingFlags.Public;

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Class", flags)
                        .SetValue(component,
                            ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>(
                                "a406d6ebea5c46bba3160246be03e96f")
                            .ToReference<BlueprintCharacterClassReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Feature", flags)
                        .SetValue(component,
                            featureLevel3.ToReference<BlueprintFeatureReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("Level", flags)
                        .SetValue(component, 7);

                    typeof(AddFeatureOnClassLevel)
                        .GetField("BeforeThisLevel", flags)
                        .SetValue(component, true);
                })
                .Configure();
        }
        public static BlueprintFeature CreateProgressionLevel7(
    BlueprintFeature featureLevel7,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteProgressionLevel7",
                "31FAD756-21F7-483D-8C5C-AD834D8CF9F5")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFeatureOnClassLevel>(component =>
                {
                    var flags = System.Reflection.BindingFlags.Instance |
                                System.Reflection.BindingFlags.NonPublic |
                                System.Reflection.BindingFlags.Public;

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Class", flags)
                        .SetValue(component,
                            ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>(
                                "a406d6ebea5c46bba3160246be03e96f")
                            .ToReference<BlueprintCharacterClassReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Feature", flags)
                        .SetValue(component,
                            featureLevel7.ToReference<BlueprintFeatureReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("Level", flags)
                        .SetValue(component, 11);

                    typeof(AddFeatureOnClassLevel)
                        .GetField("BeforeThisLevel", flags)
                        .SetValue(component, true);
                })
                .Configure();
        }
        public static BlueprintFeature CreateProgressionLevel11(
    BlueprintFeature featureLevel11,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteProgressionLevel11",
                "B9EF0C09-C089-4017-A6D0-A6839E877835")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFeatureOnClassLevel>(component =>
                {
                    var flags = System.Reflection.BindingFlags.Instance |
                                System.Reflection.BindingFlags.NonPublic |
                                System.Reflection.BindingFlags.Public;

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Class", flags)
                        .SetValue(component,
                            ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>(
                                "a406d6ebea5c46bba3160246be03e96f")
                            .ToReference<BlueprintCharacterClassReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Feature", flags)
                        .SetValue(component,
                            featureLevel11.ToReference<BlueprintFeatureReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("Level", flags)
                        .SetValue(component, 13);

                    typeof(AddFeatureOnClassLevel)
                        .GetField("BeforeThisLevel", flags)
                        .SetValue(component, true);
                })
                .Configure();
        }
        public static BlueprintFeature CreateProgressionLevel13(
    BlueprintFeature featureLevel13,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteProgressionLevel13",
                "312CFC2D-7979-4213-829D-A0D2B3CE8BC9")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFeatureOnClassLevel>(component =>
                {
                    var flags = System.Reflection.BindingFlags.Instance |
                                System.Reflection.BindingFlags.NonPublic |
                                System.Reflection.BindingFlags.Public;

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Class", flags)
                        .SetValue(component,
                            ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>(
                                "a406d6ebea5c46bba3160246be03e96f")
                            .ToReference<BlueprintCharacterClassReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Feature", flags)
                        .SetValue(component,
                            featureLevel13.ToReference<BlueprintFeatureReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("Level", flags)
                        .SetValue(component, 17);

                    typeof(AddFeatureOnClassLevel)
                        .GetField("BeforeThisLevel", flags)
                        .SetValue(component, true);
                })
                .Configure();
        }
        public static BlueprintFeature CreateProgressionLevel17(
    BlueprintFeature featureLevel17,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteProgressionLevel17",
                "0B700189-9A68-4744-9B3D-C5324C97F11B")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFeatureOnClassLevel>(component =>
                {
                    var flags = System.Reflection.BindingFlags.Instance |
                                System.Reflection.BindingFlags.NonPublic |
                                System.Reflection.BindingFlags.Public;

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Class", flags)
                        .SetValue(component,
                            ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>(
                                "a406d6ebea5c46bba3160246be03e96f")
                            .ToReference<BlueprintCharacterClassReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Feature", flags)
                        .SetValue(component,
                            featureLevel17.ToReference<BlueprintFeatureReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("Level", flags)
                        .SetValue(component, 19);

                    typeof(AddFeatureOnClassLevel)
                        .GetField("BeforeThisLevel", flags)
                        .SetValue(component, true);
                })
                .Configure();
        }
        public static BlueprintFeature CreateProgressionLevel19(
    BlueprintFeature featureLevel19,
    UnityEngine.Sprite icon)
        {
            return FeatureConfigurator.New(
                "HydraShifterBiteProgressionLevel19",
                "FED67FE8-D59F-434E-AA55-272568CDB89A")
                .SetDisplayName("HydraBite.Name")
                .SetDescription("HydraBite.Description")
                .SetIcon(icon)
                .SetIsClassFeature()
                .SetRanks(1)
                .AddComponent<AddFeatureOnClassLevel>(component =>
                {
                    var flags = System.Reflection.BindingFlags.Instance |
                                System.Reflection.BindingFlags.NonPublic |
                                System.Reflection.BindingFlags.Public;

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Class", flags)
                        .SetValue(component,
                            ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>(
                                "a406d6ebea5c46bba3160246be03e96f")
                            .ToReference<BlueprintCharacterClassReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("m_Feature", flags)
                        .SetValue(component,
                            featureLevel19.ToReference<BlueprintFeatureReference>());

                    typeof(AddFeatureOnClassLevel)
                        .GetField("Level", flags)
                        .SetValue(component, 19);

                    typeof(AddFeatureOnClassLevel)
                        .GetField("BeforeThisLevel", flags)
                        .SetValue(component, false);
                })
                .Configure();
        }
    }
}