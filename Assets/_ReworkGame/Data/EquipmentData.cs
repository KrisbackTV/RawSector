using System;


public class EquipmentData : IEquipmentDataProvider
{
    private InventoryData _primaryGun;
    private InventoryData _secondaryGun;
    private InventoryData _knife;
    private InventoryData _grenade;
    private InventoryData _armor;
    private InventoryData _backpack;

    public EquipmentData Equipment => this;

    public EquipmentType ActiveSlot { get; private set; } = EquipmentType.PrimaryGun;
    public event Action<ItemInstance> OnActiveItemChanged;

    public EquipmentData()
    {
        _primaryGun = new InventoryData(1, "PrimaryGunSlot", EquipmentType.PrimaryGun);
        _secondaryGun = new InventoryData(1, "SecondaryGunSlot", EquipmentType.SecondaryGun);
        _knife = new InventoryData(1, "KnifeSlot", EquipmentType.Knife);
        _grenade = new InventoryData(1, "GrenadeSlot", EquipmentType.Grenade);
        _armor = new InventoryData(1, "ArmorSlot", EquipmentType.Armor);
        _backpack = new InventoryData(1, "BackpackSlot", EquipmentType.Backpack);


        _primaryGun.OnChanged += (inv) => HandleSlotChanged(EquipmentType.PrimaryGun);
        _secondaryGun.OnChanged += (inv) => HandleSlotChanged(EquipmentType.SecondaryGun);
        _knife.OnChanged += (inv) => HandleSlotChanged(EquipmentType.Knife);
        _grenade.OnChanged += (inv) => HandleSlotChanged(EquipmentType.Grenade);
    }

    private void HandleSlotChanged(EquipmentType changedSlot)
    {
        // Если изменился слот, который сейчас в руках — сообщаем визуалу
        if (ActiveSlot == changedSlot)
        {
            OnActiveItemChanged?.Invoke(ActiveHandItem);
        }
    }

    public InventoryData GetInventoryForSlot(EquipmentType type)
    {
        return type switch
        {
            EquipmentType.PrimaryGun => _primaryGun,
            EquipmentType.SecondaryGun => _secondaryGun,
            EquipmentType.Knife => _knife,
            EquipmentType.Grenade => _grenade,
            EquipmentType.Armor => _armor,
            EquipmentType.Backpack => _backpack,
            _ => null
        };
    }

    public ItemInstance ActiveHandItem
    {
        get
        {
            // Если выбран слот рук (1, 2, 3, 4)
            if (ActiveSlot == EquipmentType.PrimaryGun ||
                ActiveSlot == EquipmentType.SecondaryGun ||
                ActiveSlot == EquipmentType.Knife ||
                ActiveSlot == EquipmentType.Grenade)
            {
                var inventory = GetInventoryForSlot(ActiveSlot);
                // Возвращаем предмет из слота (если он там есть)
                if (inventory != null && inventory._itemList.Count > 0)
                    return inventory._itemList[0];
            }
            return null;
        }
    }

    public void ChangeActiveSlot(EquipmentType newSlot)
    {
        if (ActiveSlot == newSlot) return;

        ActiveSlot = newSlot;
        GameLog.LogDebug($"Активный слот: {newSlot}");

        OnActiveItemChanged?.Invoke(ActiveHandItem);
    }

    public ItemInstance RemoveItemToSlot(EquipmentType slotType)
    {
        if(slotType == EquipmentType.Noon) return null;
        
        InventoryData slot = GetInventoryForSlot(slotType);
        if (slot.HasItem)
        {
            ItemInstance item = slot._itemList[0];
            int amount = Math.Max(1, item.Amount);
            slot.TryRemoveItem(item, amount);

            item.Amount = amount;
            return item;
        }

        return null;
    }

    public bool TryAddItemToSlot(ItemInstance item, EquipmentType equipmentType)
    {
        if(item == null || equipmentType == EquipmentType.Noon) return false;

        InventoryData slot = GetInventoryForSlot(equipmentType);
        if (slot != null && !slot.HasItem)
        {
            return slot.TryAddItem(item) > 0;
        }

        return false;
    }
}
