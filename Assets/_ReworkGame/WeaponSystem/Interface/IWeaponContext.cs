using UnityEngine;

public interface IWeaponContext
{
    Camera _entityCamera {  get; }
    IAmmoProvider _ammoProvider { get; }
    ItemInstance _currentWeaponData { get; }
    WeaponFacts _weaponFacts { get; }
}
