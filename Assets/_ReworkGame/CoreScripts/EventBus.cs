using System;
using UnityEngine;

public static class EventBus
{
    public static event Action<InventoryData> OnContainerOpened;
    public static void OpenContainer(InventoryData data) => OnContainerOpened?.Invoke(data);
    public static event Action<InventoryData> OnAreaClicked;
    public static void AreaClicked(InventoryData area) => OnAreaClicked?.Invoke(area);
    public static event Action<InventoryData, ItemInstance> OnItemClicked;
    public static void ItemClicked(InventoryData area, ItemInstance item) => OnItemClicked?.Invoke(area, item);
    public static event Action<ItemInstance, bool> OnItemHighlightChanged;
    public static void HighlightItem(ItemInstance item, bool isSelected) => OnItemHighlightChanged?.Invoke(item, isSelected);


    public static event Action<InventoryUIContext> OnInventoryUIOpened;
    public static void OpenInventoryUI(InventoryUIContext context) => OnInventoryUIOpened?.Invoke(context);


    public static event Action OnCloseVindow;
    public static void CloseInventoryUI() => OnCloseVindow?.Invoke();

    public static event Action<ItemInstance, Vector3> OnSpawnItemRequested;
    public static void RequestSpawnItem(ItemInstance item, Vector3 position)
    {
        OnSpawnItemRequested?.Invoke(item, position);
    }
}
