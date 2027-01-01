using UnityEngine;

public class UnitItemActions : MonoBehaviour, IEntityModule
{
    private Transform entityTransform;
    private IEquipmentDataProvider _equipmentDataProvider;

    public void OnEntityInitializer(IEntityContext context)
    {
        if (context == null) return;

        entityTransform = context.EntityObj.transform;
        _equipmentDataProvider = context.EquipmentDataProvider;
    }

    
    public bool CanExecute(ItemActionType action, ItemInstance item, InventoryData sourceInventory)
    {
        if(item == null || item.Data == null) return false;

        return action switch
        {
            ItemActionType.Drop => sourceInventory != null,
            ItemActionType.Equip => _equipmentDataProvider != null,
            ItemActionType.Use => false,
            _ => false
        };
    }

    public bool TryExecute(ItemActionType action, ItemInstance item, InventoryData sourceInventory)
    {
        if(!CanExecute(action, item, sourceInventory))
            return false;

        bool executed = action switch
        {
            ItemActionType.Drop => HandleDrop(item, sourceInventory),
            ItemActionType.Equip => HandleEquipItem(item, sourceInventory),
            ItemActionType.Use => false,
            _ => false
        };

        //if (executed)
        //    OnActionExecuted?.Invoke(action, item);

        return executed;
    }

    private bool HandleEquipItem(ItemInstance item, InventoryData sourceInventory)
    {
        if (item == null || sourceInventory == null || _equipmentDataProvider == null)
        {
            GameLog.LogWarning($"[Equip] Null guard: item={item != null}, src={sourceInventory != null}, eq={_equipmentDataProvider != null}");
            return false;
        }

        if (!item.Data.TryGetModule<EquippableData>(out var equipableData))
        {
            GameLog.LogWarning($"[Equip] Нет EquippableData у {item.Data._itemName}");
            return false;
        }

        var equipment = _equipmentDataProvider.Equipment;
        var slotType = equipableData._equipmentType;
        var targetSlot = equipment.GetInventoryForSlot(slotType);
        GameLog.LogDebug($"[Equip] Start: item={item.Data._itemName}, slot={slotType}, src={sourceInventory._containerName}, target={targetSlot?._containerName}, hasItem={targetSlot?.HasItem}");

        if (targetSlot == null || sourceInventory == targetSlot)
        {
            GameLog.LogWarning("[Equip] targetSlot null или совпадает с sourceInventory");
            return false;
        }

        int amountToEquip = item.Amount;
        if (amountToEquip <= 0)
        {
            GameLog.LogWarning($"[Equip] amountToEquip={amountToEquip}");
            return false;
        }

        ItemInstance sourceItem = sourceInventory._itemList.Contains(item)
            ? item
            : sourceInventory._itemList.Find(x => x != null && x.Data == item.Data && x.Amount >= amountToEquip);

        if (sourceItem == null)
        {
            GameLog.LogWarning($"[Equip] Не найден в sourceInventory ({sourceInventory._containerName})");
            return false;
        }

        if (!targetSlot.HasItem)
        {
            bool removed = sourceInventory.TryRemoveItem(sourceItem, amountToEquip);
            GameLog.LogDebug($"[Equip] Empty slot: removed={removed}");
            if (!removed) return false;

            var equippedCopy = new ItemInstance(sourceItem.Data, amountToEquip);
            bool added = equipment.TryAddItemToSlot(equippedCopy, slotType);
            GameLog.LogDebug($"[Equip] Empty slot: added={added}");
            if (!added)
            {
                sourceInventory.TryAddItem(new ItemInstance(sourceItem.Data, amountToEquip));
                return false;
            }
            return true;
        }

        ItemInstance oldEquipped = equipment.RemoveItemToSlot(slotType);
        GameLog.LogDebug($"[Equip] Swap: oldEquipped={oldEquipped?.Data?._itemName}");
        if (oldEquipped == null) return false;

        bool removedNew = sourceInventory.TryRemoveItem(sourceItem, amountToEquip);
        GameLog.LogDebug($"[Equip] Swap: removedNew={removedNew}");
        if (!removedNew)
        {
            equipment.TryAddItemToSlot(oldEquipped, slotType);
            return false;
        }

        var newEquipped = new ItemInstance(sourceItem.Data, amountToEquip);
        bool addedNew = equipment.TryAddItemToSlot(newEquipped, slotType);
        GameLog.LogDebug($"[Equip] Swap: addedNew={addedNew}");
        if (!addedNew)
        {
            sourceInventory.TryAddItem(new ItemInstance(sourceItem.Data, amountToEquip));
            equipment.TryAddItemToSlot(oldEquipped, slotType);
            return false;
        }

        int addedBack = sourceInventory.TryAddItem(oldEquipped);
        GameLog.LogDebug($"[Equip] Swap: addedBack={addedBack}/{oldEquipped.Amount}");
        if (addedBack < oldEquipped.Amount && entityTransform != null)
        {
            int leftover = oldEquipped.Amount - addedBack;
            Vector3 dropPos = entityTransform.position + entityTransform.forward * 1.5f;
            EventBus.RequestSpawnItem(new ItemInstance(oldEquipped.Data, leftover), dropPos);
        }

        return true;
    }

    private bool HandleDrop(ItemInstance item, InventoryData sourceInventory)
    {
        if(item == null || sourceInventory == null || entityTransform == null) return false;

        int amountToDrop = item.Amount;
        if (amountToDrop <= 0)
            return false;

        if (!sourceInventory.TryRemoveItem(item, amountToDrop))
            return false;

        ItemInstance ItemToDrop = new ItemInstance(item.Data, amountToDrop);
        Vector3 spawnPos = entityTransform.position + entityTransform.forward * 1.5f;

        EventBus.RequestSpawnItem(ItemToDrop, spawnPos);
        return true;
    }
}