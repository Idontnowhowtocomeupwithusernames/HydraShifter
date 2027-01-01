
using BlueprintCore.Blueprints.Configurators.UnitLogic.Buffs;
using BlueprintCore.Blueprints.CustomConfigurators.UnitLogic.Buffs;
using Kingmaker.Designers.Mechanics.Buffs;
using Kingmaker.Enums;
using Kingmaker.ResourceLinks;
using Kingmaker.UnitLogic.Buffs;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.Visual;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraPolymorphTestBuff
    {
        public static BlueprintBuff Create()
        {
            var enterTransition = new Polymorph.VisualTransitionSettings
            {
                OldPrefabVisibilityTime = 1.0f,
                OldPrefabFX = new PrefabLink
                {
                    AssetId = "4a20b3faf3bc9f843beca22ea1551bc6"
                },
                NewPrefabFX = new PrefabLink
                {
                    AssetId = "0753db784771b574ea53a9e051ea980b"
                },
                ScaleTime = 2.0f,
                ScaleOldPrefab = true,
                ScaleNewPrefab = true
            };

            var exitTransition = new Polymorph.VisualTransitionSettings
            {
                OldPrefabVisibilityTime = 2.0f,
                OldPrefabFX = new PrefabLink
                {
                    AssetId = "c6ec8403da2bcc046bc84f69229b20db"
                },
                NewPrefabFX = new PrefabLink
                {
                    AssetId = "79d1d92a2250c81468eff7c26edf1d57"
                },
                ScaleTime = 2.0f,
                ScaleOldPrefab = true,
                ScaleNewPrefab = true
            };

            return BuffConfigurator.New(
                    "HydraPolymorphTestBuff",
                    "D6A82C31-7E94-4F56-9B12-8C3F5A1E7042")
.AddPolymorph(
    prefab: "b4b64be1ff38b2d44a48e58e9ac3a75d",
    prefabFemale: "b4b64be1ff38b2d44a48e58e9ac3a75d",
    enterTransition: enterTransition,
    exitTransition: exitTransition,
    size: Size.Medium)



                .AddComponent<HydraViewDiagnostic>()

                .Configure();
        }
    }
}
