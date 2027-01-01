
using BlueprintCore.Blueprints.CustomConfigurators.UnitLogic.Buffs;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Items.Weapons;
using Kingmaker.Designers.Mechanics.Buffs;
using Kingmaker.UnitLogic.Buffs;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using System;
using System.Reflection;
using Kingmaker.Enums.Damage;
using Kingmaker.UnitLogic.FactLogic;
using Kingmaker.Designers.Mechanics.Facts;

namespace HydraShifterMod.Systems.Blueprints
{
    public static class HydraBiteBuff
    {
        private const string BuffGuid =
            "a31f6c2e9b784d05a6e3f812c7d9405b";

        public static BlueprintBuff Create(BlueprintItemWeapon weapon)
        {
            var buff = BuffConfigurator.New(
                    "HydraShifterBiteBuff",
                    BuffGuid)
                .SetDescription("HydraBite.Description")
                .AddComponent<EmptyHandWeaponOverride>(component =>
                {
                    component.IsPermanent = false;
                    component.IsMonkUnarmedStrike = false;

                    var weaponReference =
                        BlueprintItemWeaponReference
                            .CreateTyped<BlueprintItemWeaponReference>(
                                weapon);

                    FieldInfo weaponField =
                        typeof(EmptyHandWeaponOverride).GetField(
                            "m_Weapon",
                            BindingFlags.Instance |
                            BindingFlags.NonPublic);

                    if (weaponField == null)
                    {
                        throw new Exception(
                            "Could not find EmptyHandWeaponOverride.m_Weapon");
                    }

                    weaponField.SetValue(
                        component,
                        weaponReference);
                })
                .AddComponent<PolymorphDamageTransfer>()
                .Configure();

            buff.Stacking = StackingType.Replace;

            return buff;
        }
        public static BlueprintBuff CreateLevel3(BlueprintItemWeapon weapon)
        {
            var buff = BuffConfigurator.New(
                    "HydraShifterBiteBuffLevel3",
                    "b72c9f41e8a34d679b5c2f0136a8d4e0")
                .SetDescription("HydraBite.Description")
                .AddComponent<EmptyHandWeaponOverride>(component =>
                {
                    component.IsPermanent = false;
                    component.IsMonkUnarmedStrike = false;

                    var weaponReference =
                        BlueprintItemWeaponReference
                            .CreateTyped<BlueprintItemWeaponReference>(weapon);

                    FieldInfo weaponField =
                        typeof(EmptyHandWeaponOverride).GetField(
                            "m_Weapon",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponField == null)
                        throw new Exception(
                            "Could not find EmptyHandWeaponOverride.m_Weapon");

                    weaponField.SetValue(component, weaponReference);
                })
                .AddComponent<AddOutgoingPhysicalDamageProperty>(component =>
                {
                    component.AddMagic = true;
                    component.AddMaterial = true;
                    component.Material =
                        PhysicalDamageMaterial.ColdIron |
                        PhysicalDamageMaterial.Silver;

                    component.CheckWeaponType = true;

                    var weaponType =
                        ResourcesLibrary.TryGetBlueprint<BlueprintWeaponType>(
                            BlueprintGuid.Parse(
                                "952e30e6cb40b454789a9db6e5f6dd09"));

                    var weaponTypeReference =
                        BlueprintWeaponTypeReference
                            .CreateTyped<BlueprintWeaponTypeReference>(weaponType);

                    FieldInfo weaponTypeField =
                        typeof(AddOutgoingPhysicalDamageProperty).GetField(
                            "m_WeaponType",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponTypeField == null)
                        throw new Exception(
                            "Could not find AddOutgoingPhysicalDamageProperty.m_WeaponType");

                    weaponTypeField.SetValue(component, weaponTypeReference);
                })
                .AddComponent<PolymorphDamageTransfer>()
                .Configure();

            buff.Stacking = StackingType.Replace;

            return buff;
        }

        public static BlueprintBuff CreateLevel7(BlueprintItemWeapon weapon)
        {
            var buff = BuffConfigurator.New(
                    "HydraShifterBiteBuffLevel7",
                    "c83e5a7b2d4f4691a6b0c8e3f5d72914")
                .SetDescription("HydraBite.Description")
                .AddComponent<EmptyHandWeaponOverride>(component =>
                {
                    component.IsPermanent = false;
                    component.IsMonkUnarmedStrike = false;

                    var weaponReference =
                        BlueprintItemWeaponReference
                            .CreateTyped<BlueprintItemWeaponReference>(weapon);

                    FieldInfo weaponField =
                        typeof(EmptyHandWeaponOverride).GetField(
                            "m_Weapon",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponField == null)
                        throw new Exception(
                            "Could not find EmptyHandWeaponOverride.m_Weapon");

                    weaponField.SetValue(component, weaponReference);
                })
                .AddComponent<AddOutgoingPhysicalDamageProperty>(component =>
                {
                    component.AddMagic = true;
                    component.AddMaterial = true;
                    component.Material =
                        PhysicalDamageMaterial.ColdIron |
                        PhysicalDamageMaterial.Silver;

                    component.CheckWeaponType = true;

                    var weaponType =
                        ResourcesLibrary.TryGetBlueprint<BlueprintWeaponType>(
                            BlueprintGuid.Parse(
                                "952e30e6cb40b454789a9db6e5f6dd09"));

                    var weaponTypeReference =
                        BlueprintWeaponTypeReference
                            .CreateTyped<BlueprintWeaponTypeReference>(weaponType);

                    FieldInfo weaponTypeField =
                        typeof(AddOutgoingPhysicalDamageProperty).GetField(
                            "m_WeaponType",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponTypeField == null)
                        throw new Exception(
                            "Could not find AddOutgoingPhysicalDamageProperty.m_WeaponType");

                    weaponTypeField.SetValue(component, weaponTypeReference);
                })
                .AddComponent<PolymorphDamageTransfer>()
                .Configure();

            buff.Stacking = StackingType.Replace;

            return buff;
        }
        public static BlueprintBuff CreateLevel11(BlueprintItemWeapon weapon)
        {
            var buff = BuffConfigurator.New(
                    "HydraShifterBiteBuffLevel11",
                    "e91f6a3b8e254c70a5d2f9b1c6e84372")
                .SetDescription("HydraBite.Description")
                .AddComponent<EmptyHandWeaponOverride>(component =>
                {
                    component.IsPermanent = false;
                    component.IsMonkUnarmedStrike = false;

                    var weaponReference =
                        BlueprintItemWeaponReference
                            .CreateTyped<BlueprintItemWeaponReference>(weapon);

                    FieldInfo weaponField =
                        typeof(EmptyHandWeaponOverride).GetField(
                            "m_Weapon",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponField == null)
                        throw new Exception(
                            "Could not find EmptyHandWeaponOverride.m_Weapon");

                    weaponField.SetValue(component, weaponReference);
                })
                .AddComponent<AddOutgoingPhysicalDamageProperty>(component =>
                {
                    component.AddMagic = true;
                    component.AddMaterial = true;
                    component.Material =
                        PhysicalDamageMaterial.ColdIron |
                        PhysicalDamageMaterial.Silver;

                    component.CheckWeaponType = true;

                    var weaponType =
                        ResourcesLibrary.TryGetBlueprint<BlueprintWeaponType>(
                            BlueprintGuid.Parse(
                                "952e30e6cb40b454789a9db6e5f6dd09"));

                    var weaponTypeReference =
                        BlueprintWeaponTypeReference
                            .CreateTyped<BlueprintWeaponTypeReference>(weaponType);

                    FieldInfo weaponTypeField =
                        typeof(AddOutgoingPhysicalDamageProperty).GetField(
                            "m_WeaponType",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponTypeField == null)
                        throw new Exception(
                            "Could not find AddOutgoingPhysicalDamageProperty.m_WeaponType");

                    weaponTypeField.SetValue(component, weaponTypeReference);
                })
                .AddComponent<PolymorphDamageTransfer>()
                .Configure();

            buff.Stacking = StackingType.Replace;

            return buff;
        }
        public static BlueprintBuff CreateLevel13(BlueprintItemWeapon weapon)
        {
            var buff = BuffConfigurator.New(
                    "HydraShifterBiteBuffLevel13",
                    "f31a8c6d2e594b70a5d9c4e1f6b28375")
                .SetDescription("HydraBite.Description")
                .AddComponent<EmptyHandWeaponOverride>(component =>
                {
                    component.IsPermanent = false;
                    component.IsMonkUnarmedStrike = false;

                    var weaponReference =
                        BlueprintItemWeaponReference
                            .CreateTyped<BlueprintItemWeaponReference>(weapon);

                    FieldInfo weaponField =
                        typeof(EmptyHandWeaponOverride).GetField(
                            "m_Weapon",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponField == null)
                        throw new Exception(
                            "Could not find EmptyHandWeaponOverride.m_Weapon");

                    weaponField.SetValue(component, weaponReference);
                })
                .AddComponent<AddOutgoingPhysicalDamageProperty>(component =>
                {
                    component.AddMagic = true;
                    component.AddMaterial = true;
                    component.Material =
                        PhysicalDamageMaterial.ColdIron |
                        PhysicalDamageMaterial.Silver;

                    component.CheckWeaponType = true;

                    var weaponType =
                        ResourcesLibrary.TryGetBlueprint<BlueprintWeaponType>(
                            BlueprintGuid.Parse(
                                "952e30e6cb40b454789a9db6e5f6dd09"));

                    var weaponTypeReference =
                        BlueprintWeaponTypeReference
                            .CreateTyped<BlueprintWeaponTypeReference>(weaponType);

                    FieldInfo weaponTypeField =
                        typeof(AddOutgoingPhysicalDamageProperty).GetField(
                            "m_WeaponType",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponTypeField == null)
                        throw new Exception(
                            "Could not find AddOutgoingPhysicalDamageProperty.m_WeaponType");

                    weaponTypeField.SetValue(component, weaponTypeReference);
                })
                .AddComponent<PolymorphDamageTransfer>()
                .Configure();

            buff.Stacking = StackingType.Replace;

            return buff;
        }
        public static BlueprintBuff CreateLevel17(BlueprintItemWeapon weapon)
        {
            var buff = BuffConfigurator.New(
                    "HydraShifterBiteBuffLevel17",
                    "a62d9e4c7f3148b5a1c6e8d2f9b37045")
                .SetDescription("HydraBite.Description")
                .AddComponent<EmptyHandWeaponOverride>(component =>
                {
                    component.IsPermanent = false;
                    component.IsMonkUnarmedStrike = false;

                    var weaponReference =
                        BlueprintItemWeaponReference
                            .CreateTyped<BlueprintItemWeaponReference>(weapon);

                    FieldInfo weaponField =
                        typeof(EmptyHandWeaponOverride).GetField(
                            "m_Weapon",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponField == null)
                        throw new Exception(
                            "Could not find EmptyHandWeaponOverride.m_Weapon");

                    weaponField.SetValue(component, weaponReference);
                })
                .AddComponent<AddOutgoingPhysicalDamageProperty>(component =>
                {
                    component.AddMagic = true;
                    component.AddMaterial = true;
                    component.Material =
                        PhysicalDamageMaterial.ColdIron |
                        PhysicalDamageMaterial.Silver;

                    component.CheckWeaponType = true;

                    var weaponType =
                        ResourcesLibrary.TryGetBlueprint<BlueprintWeaponType>(
                            BlueprintGuid.Parse(
                                "952e30e6cb40b454789a9db6e5f6dd09"));

                    var weaponTypeReference =
                        BlueprintWeaponTypeReference
                            .CreateTyped<BlueprintWeaponTypeReference>(weaponType);

                    FieldInfo weaponTypeField =
                        typeof(AddOutgoingPhysicalDamageProperty).GetField(
                            "m_WeaponType",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponTypeField == null)
                        throw new Exception(
                            "Could not find AddOutgoingPhysicalDamageProperty.m_WeaponType");

                    weaponTypeField.SetValue(component, weaponTypeReference);
                })
                .AddComponent<PolymorphDamageTransfer>()
                .Configure();

            buff.Stacking = StackingType.Replace;

            return buff;
        }
        public static BlueprintBuff CreateLevel19(BlueprintItemWeapon weapon)
        {
            var buff = BuffConfigurator.New(
                    "HydraShifterBiteBuffLevel19",
                    "b84e2c7d5f9146a3c6d0e8f2b7a53941")
                .SetDescription("HydraBite.Description")
                .AddComponent<EmptyHandWeaponOverride>(component =>
                {
                    component.IsPermanent = false;
                    component.IsMonkUnarmedStrike = false;

                    var weaponReference =
                        BlueprintItemWeaponReference
                            .CreateTyped<BlueprintItemWeaponReference>(weapon);

                    FieldInfo weaponField =
                        typeof(EmptyHandWeaponOverride).GetField(
                            "m_Weapon",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponField == null)
                        throw new Exception(
                            "Could not find EmptyHandWeaponOverride.m_Weapon");

                    weaponField.SetValue(component, weaponReference);
                })
                .AddComponent<IgnoreDamageReductionOnAttack>(component =>
                {
                    component.OnlyOnFullAttack = false;
                    component.OnlyOnFirstAttack = false;
                    component.CriticalHit = false;
                    component.CheckEnemyFact = false;
                    component.OnlyNaturalAttacks = true;

                    var weaponType =
                        ResourcesLibrary.TryGetBlueprint<BlueprintWeaponType>(
                            BlueprintGuid.Parse(
                                "952e30e6cb40b454789a9db6e5f6dd09"));

                    var weaponTypeReference =
                        BlueprintWeaponTypeReference
                            .CreateTyped<BlueprintWeaponTypeReference>(weaponType);

                    FieldInfo weaponTypeField =
                        typeof(IgnoreDamageReductionOnAttack).GetField(
                            "m_WeaponType",
                            BindingFlags.Instance | BindingFlags.NonPublic);

                    if (weaponTypeField == null)
                        throw new Exception(
                            "Could not find IgnoreDamageReductionOnAttack.m_WeaponType");

                    weaponTypeField.SetValue(component, weaponTypeReference);
                })
                .AddComponent<PolymorphDamageTransfer>()
                .Configure();

            buff.Stacking = StackingType.Replace;

            return buff;
        }
    }
}
