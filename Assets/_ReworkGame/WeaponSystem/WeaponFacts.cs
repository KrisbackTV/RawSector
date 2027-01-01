using System;
using UnityEngine;

public class WeaponFacts
{
    public ItemInstance _currentWeaponInstance;

    public event Action<ItemData> OnLoadedAmmoChanged;

    public WeaponFacts(ItemInstance weaponData)
    {
        _currentWeaponInstance = weaponData;

        var modes = _currentWeaponInstance?.WeaponModule?.gunStats.availableModes;
        CurrentFireMode = (modes != null && modes.Count > 0)
            ? modes[0]
            : FireMode.Single;
    }


    public int CurrentAmmo
    {
        get => _currentWeaponInstance != null ? _currentWeaponInstance.CurrentAmmo : 0;
        set
        {
            if (_currentWeaponInstance == null) return;
            _currentWeaponInstance.CurrentAmmo = Math.Max(0, value);
            _currentWeaponInstance.NotifyChange();
        }
    }
    public int MaxAmmo
    {
        get
        {
            return _currentWeaponInstance.WeaponModule != null ? _currentWeaponInstance.WeaponModule.gunStats.maxAmmo : 0;
        }
    }

    public ItemData LoadedAmmoData => _currentWeaponInstance?.LoadedAmmoData;

    public AmmoData LoadedAmmoModule
    {
        get
        {
            var loaded = LoadedAmmoData;
            if (loaded == null) return null;
            return loaded.TryGetModule<AmmoData>(out var ammo) ? ammo : null;
        }
    }

    public void SetLoadedAmmo(ItemData ammoData, int amount)
    {
        if (_currentWeaponInstance == null) return;

        _currentWeaponInstance.SetLoadedAmmo(ammoData, amount);
        OnLoadedAmmoChanged?.Invoke(_currentWeaponInstance.LoadedAmmoData);
    }

    public void ClearLoadedAmmo()
    {
        if (_currentWeaponInstance == null) return;

        _currentWeaponInstance.ClearLoadedAmmo();
        OnLoadedAmmoChanged?.Invoke(null);
    }

    // --- Состояния ввода ---
    public bool IsFiring = false; // Зажат ли ЛКМ (пишет WeaponManager)
    public bool IsAiming = false; // Зажат ли ПКМ (пишет WeaponManager)

    // --- Состояния механик ---
    public bool IsReloading = false; // Идет ли перезарядка (пишет ReloadModule)

    public FireMode CurrentFireMode;
    public bool IsBursting = false; 
    public bool HasFiredThisPress = false;
}
