using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryData : IInventoryProvider
{
    public InventoryData Inventory { get => this; }

    public string _containerName = "default";
    public List<ItemInstance> _itemList;
    public int _maxSlots {  get; private set; }
    public EquipmentType _equipmentType = EquipmentType.Noon;
    public event Action<InventoryData> OnChanged;

    public InventoryData(int maxSlots, string name, EquipmentType equipmentType)
    {
        _maxSlots = maxSlots;
        _containerName = name;
        _equipmentType = equipmentType;
        _itemList = new List<ItemInstance>();
    }

    public void NotifyChange()
    {
        OnChanged?.Invoke(this);
    }

    public int TryAddItem(ItemInstance newItem)
    {
        if(newItem == null) return 0;

        if (_equipmentType != EquipmentType.Noon)
        {
            if (newItem._itemData._equipmentType != _equipmentType)
            {
                GameLog.LogInfo($"Не удалось положить предмет {newItem._itemData._itemName} в слот {_equipmentType}");
                return 0;
            }
        }

        int remaining = newItem._amount;

        foreach (var item in _itemList)
        {
            if (remaining <= 0) break;

            if (item != null && item._itemData._id == newItem._itemData._id && item._amount < item._itemData._maxStack)
            {
                int space = item._itemData._maxStack - item._amount;
                int toAdd = Math.Min(space, remaining);

                item._amount += toAdd;
                remaining -= toAdd;
            }
        }

        while (remaining > 0 && _itemList.Count < _maxSlots)
        {
            int amountForNewSlot = Math.Min(remaining, newItem._itemData._maxStack);
            var copy = new ItemInstance(newItem._itemData, amountForNewSlot);
            _itemList.Add(copy);
            remaining -= amountForNewSlot;
        }

        int added = newItem._amount - remaining;
        if (added > 0) NotifyChange();

        return added;
    }

    public bool TryRemoveItem(ItemInstance item, int amount = 1)
    {
        if (item == null || amount <= 0) return false;

        if (!_itemList.Contains(item))
        {
            GameLog.LogInfo($"Удаление предмета не удалось (такого предмета нет в инвентаре");
            return false;
        }

        if (amount > item._amount)
        {
            GameLog.LogWarning($"Попытка удалить {amount} предметов, но есть только {item._amount}. Удаляем всё");
        }

        item._amount -= amount;

        if(item._amount <= 0)
            _itemList.Remove(item);


        NotifyChange();
        return true;
    }
}
