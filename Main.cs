
using BlueprintCore.Utils;
using HarmonyLib;
using HydraShifterMod.Systems.Blueprints;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Items.Weapons;
using Kingmaker.Localization;
using System;
using System.IO;
using System.Reflection;
using UnityModManagerNet;

namespace HydraShifterMod
{
    public static class Main
    {
        private static Harmony _harmony;

        public static Action<string> Log;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            modEntry.Logger.Log("Hydra Shifter Mod loaded successfully.");

            Log = message => modEntry.Logger.Log(message);

            _harmony = new Harmony("HydraShifterMod.Diagnostics");
            _harmony.PatchAll(Assembly.GetExecutingAssembly());

            Log("Diagnostic Harmony patches installed.");

            modEntry.OnUpdate = (entry, deltaTime) =>
            {
                if (LocalizationManager.CurrentPack == null)
                    return;

                entry.OnUpdate = null;

                try
                {
                    string localizationPath = Path.Combine(
                        entry.Path,
                        "LocalizedStrings.json");

                    LocalizationTool.LoadLocalizationPack(localizationPath);

                    entry.Logger.Log("Localization loaded successfully.");

                    var originalBite = ResourcesLibrary.TryGetBlueprint<BlueprintItemWeapon>(
    BlueprintGuid.Parse("61bc14eca5f8c1040900215000cfc218"));


                    // Level 1
                    var weapon = HydraBiteWeapon.Create(originalBite);
                    var buff = HydraBiteBuff.Create(weapon);
                    var feature = HydraBiteFeature.Create(
                    HydraBiteAbility.Create(buff, originalBite.Icon),
                    originalBite.Icon);
                    var progressionLevel1 = HydraBiteFeature.CreateProgressionLevel1(
                    feature,
                    originalBite.Icon);

                    entry.Logger.Log("Hydra Bite Level 1 progression feature created successfully.");
                    entry.Logger.Log("Hydra Bite Level 1 feature created successfully.");
                    entry.Logger.Log("Hydra Bite level 1 created successfully.");


                    // Level 3
                    var buffLevel3 = HydraBiteBuff.CreateLevel3(weapon);
                    var featureLevel3 = HydraBiteFeature.CreateLevel3(
                    HydraBiteAbility.CreateLevel3(buffLevel3, originalBite.Icon),
                    originalBite.Icon);
                    var progressionLevel3 = HydraBiteFeature.CreateProgressionLevel3(
                    featureLevel3,
                    originalBite.Icon);

                    entry.Logger.Log("Hydra Bite Level 3 progression feature created successfully.");

                    entry.Logger.Log("Hydra Bite Level 3 feature created successfully.");
           


                    // Level 7
                    var weaponLevel7 = HydraBiteWeapon.CreateLevel7(originalBite);
                    entry.Logger.Log("Hydra Bite level 7 weapon blueprint created successfully.");

                    var buffLevel7 = HydraBiteBuff.CreateLevel7(weaponLevel7);
                    var featureLevel7 = HydraBiteFeature.CreateLevel7(
                    HydraBiteAbility.CreateLevel7(buffLevel7, originalBite.Icon),
                    originalBite.Icon);
                    var progressionLevel7 = HydraBiteFeature.CreateProgressionLevel7(
                    featureLevel7,
                    originalBite.Icon);

                    entry.Logger.Log("Hydra Bite Level 7 progression feature created successfully.");

                    entry.Logger.Log("Hydra Bite Level 7 feature created successfully.");



                    // Level 11
                    var weaponLevel11 = HydraBiteWeapon.CreateLevel11(originalBite);
                    entry.Logger.Log("Hydra Bite Level 11 weapon blueprint created successfully.");

                    var buffLevel11 = HydraBiteBuff.CreateLevel11(weaponLevel11);

                    var featureLevel11 = HydraBiteFeature.CreateLevel11(
                        HydraBiteAbility.CreateLevel11(buffLevel11, originalBite.Icon),
                        originalBite.Icon);
                    var progressionLevel11 = HydraBiteFeature.CreateProgressionLevel11(
                    featureLevel11,
                    originalBite.Icon);

                    entry.Logger.Log("Hydra Bite Level 11 progression feature created successfully.");


                    entry.Logger.Log("Hydra Bite Level 11 feature created successfully.");


                    // Level 13
                    var weaponLevel13 = HydraBiteWeapon.CreateLevel13(originalBite);
                    entry.Logger.Log("Hydra Bite Level 13 weapon blueprint created successfully.");

                    var buffLevel13 = HydraBiteBuff.CreateLevel13(weaponLevel13);

                    var featureLevel13 = HydraBiteFeature.CreateLevel13(
                        HydraBiteAbility.CreateLevel13(buffLevel13, originalBite.Icon),
                        originalBite.Icon);
                    var progressionLevel13 = HydraBiteFeature.CreateProgressionLevel13(
                    featureLevel13,
                    originalBite.Icon);

                    entry.Logger.Log("Hydra Bite Level 13 progression feature created successfully.");

                    entry.Logger.Log("Hydra Bite Level 13 feature created successfully.");
                    // Level 17
                    var weaponLevel17 = HydraBiteWeapon.CreateLevel17(originalBite);
                    entry.Logger.Log("Hydra Bite Level 17 weapon blueprint created successfully.");

                    var buffLevel17 = HydraBiteBuff.CreateLevel17(weaponLevel17);

                    var featureLevel17 = HydraBiteFeature.CreateLevel17(
                        HydraBiteAbility.CreateLevel17(buffLevel17, originalBite.Icon),
                        originalBite.Icon);
                    var progressionLevel17 = HydraBiteFeature.CreateProgressionLevel17(
                    featureLevel17,
                    originalBite.Icon);

                    entry.Logger.Log("Hydra Bite Level 17 progression feature created successfully.");

                    entry.Logger.Log("Hydra Bite Level 17 feature created successfully.");


                    // Level 19
                    var buffLevel19 = HydraBiteBuff.CreateLevel19(weaponLevel17);

                    var featureLevel19 = HydraBiteFeature.CreateLevel19(
                        HydraBiteAbility.CreateLevel19(buffLevel19, originalBite.Icon),
                        originalBite.Icon);
                    var progressionLevel19 = HydraBiteFeature.CreateProgressionLevel19(
                    featureLevel19,
                    originalBite.Icon);

                    entry.Logger.Log("Hydra Bite Level 19 progression feature created successfully.");

                    entry.Logger.Log("Hydra Bite Level 19 feature created successfully.");

                    // Hydra Minor Aspect
                    var minorAspectResource = HydraMinorAspectResource.Create();
                    entry.Logger.Log("Hydra Minor Aspect resource created successfully.");

                    var level5Defence = HydraMinorAspectFeature.CreateLevel5Defence();
                    entry.Logger.Log("Hydra Minor Aspect level 5 defence created.");

                    var level15Defence = HydraMinorAspectFeature.CreateLevel15Defence();
                    entry.Logger.Log("Hydra Minor Aspect level 15 defence created.");

                    var level5Container = HydraMinorAspectFeature.CreateLevel5Container(
                        level5Defence);
                    entry.Logger.Log("Hydra Minor Aspect level 5 container created.");

                    var minorAspectBuff = HydraMinorAspectBuff.Create(
                        level5Container,
                        level15Defence);
                    entry.Logger.Log("Hydra Minor Aspect buff created successfully.");

                    HydraPolymorphTestBuff.Create();



                    var minorAspectAbility = HydraMinorAspectAbility.Create(
                        minorAspectBuff,
                        minorAspectResource,
                        originalBite.Icon);
                    entry.Logger.Log("Hydra Minor Aspect ability created successfully.");



                    var minorAspectFeature = HydraMinorAspectFeature.Create(
                        minorAspectAbility,
                        minorAspectResource,
                        originalBite.Icon);
                    entry.Logger.Log("Hydra Minor Aspect feature created successfully.");

                    HydraShifterArchetype.AddBiteProgressionUIGroup();

                    var archetype = HydraShifterArchetype.Create();

                    entry.Logger.Log("Hydra Shifter archetype blueprint created successfully.");
                }




                catch (Exception ex)
                {
                    entry.Logger.LogException(
                        "Failed to initialize Hydra Shifter Mod.", ex);
                }
            };

            return true;
        }
    }
}
