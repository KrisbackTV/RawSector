using System;
using UnityEngine;


public class ItemInstance
{
    public ItemData Data {  get; }
    public int Amount { get; set; }
    public float Durability { get; set; }
    public int CurrentAmmo { get; set; }
    public ItemData LoadedAmmoData { get; private set; }
    public event Action<ItemInstance> OnChange;
    public void NotifyChange() => OnChange?.Invoke(this);


    public string _itemName => Data._itemName;
    public Sprite _itemSlotSprite => Data._itemSlotSprite;
    public Sprite _itemInventorySprite => Data._itemInventorySprite;


    public StackableData StackableModule { get; set; }
    public EquippableData EquippableModule { get; set; }
    public DurabilityData DurabilityModule { get; set; }
    public WeaponData WeaponModule { get; set; }
    public AmmoData AmmoModule { get; set; }

    public ItemInstance(ItemData data, int count = 1, bool fullMagazine = false)
    {
        Data = data;
        Amount = Mathf.Max(1, count);


        data.TryGetModule<StackableData>(out var stackable);
        StackableModule = stackable;

        data.TryGetModule<EquippableData>(out var equipable);
        EquippableModule = equipable;
        
        data.TryGetModule<DurabilityData>(out var durability);
        DurabilityModule = durability;
        
        data.TryGetModule<WeaponData>(out var weapon);
        WeaponModule = weapon;
        
        data.TryGetModule<AmmoData>(out var ammo);
        AmmoModule = ammo;


        Durability = DurabilityModule != null ? DurabilityModule.maxDurability : 100f;

        if (WeaponModule != null && fullMagazine)
        {
            CurrentAmmo = weapon.gunStats.maxAmmo;
            LoadedAmmoData = weapon.gunStats.compatibleAmmo;
        }
        else
        {
            CurrentAmmo = 0;
            LoadedAmmoData = null;
        }

        NotifyChange();
    }


    public void SetLoadedAmmo(ItemData ammoData, int amount)
    {
        CurrentAmmo = Mathf.Max(0, amount);
        LoadedAmmoData = CurrentAmmo > 0 ? ammoData : null;
        NotifyChange();
    }

    public void ClearLoadedAmmo()
    {
        CurrentAmmo = 0;
        LoadedAmmoData = null;
        NotifyChange();
    }


    public float GetTotalWeight()
    {
        int multiplier = Data.HasModule<StackableData>() ? Amount : 1;
        return Data._weight * multiplier;
    }
}
