using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryData : IInventoryDataProvider
{
    public InventoryData Inventory { get => this; }

    public string _containerName = "default";
    public List<ItemInstance> _itemList;
    public bool HasItem => _itemList != null && _itemList.Count > 0;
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
            if (newItem.EquippableModule != null && newItem.EquippableModule._equipmentType != _equipmentType)
            {
                GameLog.LogInfo($"Не удалось положить предмет {newItem.Data._itemName} в слот {_equipmentType}");
                return 0;
            }
        }

        int remaining = newItem.Amount;
        bool isStackable = newItem.StackableModule != null;

        foreach (var item in _itemList)
        {
            if (remaining <= 0) break;

            if (isStackable && 
                item != null && 
                item.Data._id == newItem.Data._id && 
                item.Amount < item.StackableModule.maxStack)
            {
                int space = item.StackableModule.maxStack - item.Amount;
                int toAdd = Math.Min(space, remaining);

                item.Amount += toAdd;
                remaining -= toAdd;
            }
        }

        while (remaining > 0 && _itemList.Count < _maxSlots)
        {
            if (newItem == null) GameLog.LogError("предмет пуст");

            int maxStack = newItem.StackableModule != null ? Math.Max(1, newItem.StackableModule.maxStack) : 1;

            int amountForNewSlot = Math.Min(remaining, maxStack);
            var copy = new ItemInstance(newItem.Data, amountForNewSlot);
            _itemList.Add(copy);
            remaining -= amountForNewSlot;
        }

        int added = newItem.Amount - remaining;
        if (added > 0) NotifyChange();

        return added;
    }

    public bool TryRemoveItem(ItemInstance item, int amount = 1)
    {
        if (item == null || amount <= 0) return false;

        if (!_itemList.Contains(item))
        {
            GameLog.LogInfo($"Удаление предмета не удалось (такого предмета нет в инвентаре)");
            return false;
        }

        if (amount > item.Amount)
        {
            GameLog.LogWarning($"Попытка удалить {amount} предметов, но есть только {item.Amount}. Удаляем всё");
        }

        item.Amount -= amount;

        if(item.Amount <= 0)
            _itemList.Remove(item);


        NotifyChange();
        return true;
    }


    public int GetItemCount(string itemId)
    {
        int total = 0;

        if (_itemList.Count > 0)
        {
            foreach (var item in _itemList)
            {
                if (item.Data._id == itemId)
                {
                    total += item.Amount;
                }
            }
        }

        return total;
    }
}
