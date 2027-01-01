using BlueprintCore.Blueprints.Configurators.Items.Weapons;
using Kingmaker.Blueprints.Items.Weapons;
using Kingmaker.Enums;
using Kingmaker.RuleSystem;
using Kingmaker.Blueprints;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraBiteWeapon
    {
        private const string WeaponGuid = "7f4c2e9a1b6d4f8c9e3a5b7d2c6f8014";

        public static BlueprintItemWeapon Create(BlueprintItemWeapon originalBite)
        {
            return ItemWeaponConfigurator.New(
                    "HydraShifterBiteWeapon",
                    WeaponGuid)
                .CopyFrom(
                    originalBite,
                    component => false)
                .SetDisplayNameText("HydraBite.Name")
                .SetOverrideDamageDice(true)
                .SetDamageDice(new DiceFormula(1, DiceType.D4))
                .Configure();
        }
        public static BlueprintItemWeapon CreateLevel7(BlueprintItemWeapon originalBite)
        {
            return ItemWeaponConfigurator.New(
                    "HydraShifterBiteWeaponLevel7",
                    "8c3e5a7b2d4f4691a6b0c8e3f5d72914")
                .CopyFrom(originalBite, component => false)
                .SetDisplayNameText("HydraBite.Name")
                .SetOverrideDamageDice(true)
                .SetDamageDice(new DiceFormula(1, DiceType.D6))
                .Configure();
        }
        public static BlueprintItemWeapon CreateLevel11(BlueprintItemWeapon originalBite)
        {
            return ItemWeaponConfigurator.New(
                    "HydraShifterBiteWeaponLevel11",
                    "d91f6a3b8e254c70a5d2f9b1c6e84372")
                .CopyFrom(originalBite, component => false)
                .SetDisplayNameText("HydraBite.Name")
                .SetOverrideDamageDice(true)
                .SetDamageDice(new DiceFormula(1, DiceType.D8))
                .Configure();
        }
        public static BlueprintItemWeapon CreateLevel13(BlueprintItemWeapon originalBite)
        {
            return ItemWeaponConfigurator.New(
                    "HydraShifterBiteWeaponLevel13",
                    "f21a8c6d4b3e4970a5d2f8c1e6b94375")
                .CopyFrom(originalBite, component => false)
                .SetDisplayNameText("HydraBite.Name")
                .SetOverrideDamageDice(true)
                .SetDamageDice(new DiceFormula(1, DiceType.D10))
                .Configure();
        }
        public static BlueprintItemWeapon CreateLevel17(BlueprintItemWeapon originalBite)
        {
            return ItemWeaponConfigurator.New(
                    "HydraShifterBiteWeaponLevel17",
                    "a73d9e2c5f8146b0a4c8d1e7f2b69530")
                .CopyFrom(originalBite, component => false)
                .SetDisplayNameText("HydraBite.Name")
                .SetOverrideDamageDice(true)
                .SetDamageDice(new DiceFormula(1, DiceType.D10))
                .AddToEnchantments("57b51dd8f352e99409dee709669e164f")
                .Configure();
        }
    }
}