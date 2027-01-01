using System;

public enum EquipmentType
{
    Noon,
    PrimaryGun,
    SecondaryGun,
    Knife,
    Grenade,
    Armor,
    Backpack
}

[Serializable]
public class EquippableData : ItemModule
{
    public EquipmentType _equipmentType = EquipmentType.Noon;
}