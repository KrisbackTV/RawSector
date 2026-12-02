using NUnit.Framework.Internal.Execution;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryService
{
    private InputService _inputService;
    private InventoryData _inventoryData = null;
    private EquipmentData _equipmentData = null;


    //DragInfo
    private InventoryData _selectedInventory;
    private ItemInstance _selectedItem;
    public bool HasSelection => _selectedItem != null;




    public InventoryService(InputService input, EquipmentData equipmentData, InventoryData playerInventory)
    {
        _inputService = input;
        _inventoryData = playerInventory;
        _equipmentData = equipmentData;

        if (_inputService != null)
        {
            _inputService.OnOpenInventory += RequestOpenPlayerInventory;
            _inputService.OnCanceledWindowPressed += RequestCloseInventory;

            _inputService.OnDropItem += RequestDropSelectedItem;
        }

        EventBus.OnContainerOpened += RequestOpenContainer;
        EventBus.OnAreaClicked += OnAreaClicked;
        EventBus.OnItemClicked += OnItemClicked;
    }

    public void RequestOpenPlayerInventory()
    {
        var context = new InventoryUIContext( _inventoryData, _equipmentData, null);

        // Отправляем событие в шину
        EventBus.OpenInventoryUI(context);
    }

    public void RequestOpenContainer(InventoryData chestInventory)
    {
        var context = new InventoryUIContext (_inventoryData, _equipmentData, chestInventory);

        EventBus.OpenInventoryUI(context);
    }

    public void RequestCloseInventory()
    {
        EventBus.CloseInventoryUI();
    }





    public void OnAreaClicked(InventoryData area)
    {
        GameLog.LogDebug($"нажали на инвентарь");
        // Если ничего не выбрано — ничего не делаем
        if (_selectedItem == null || area == null)
        {
            return;
        }

        // Пытаемся переместить выбранный предмет в эту область
        bool success = TryMoveItem(_selectedInventory, _selectedItem, area);

        if (success)
        {
            GameLog.LogDebug($"предмет есть в руке, успешно переместили");
        }
        else
        {
            GameLog.LogDebug($"Предмет НЕ удалось переместить");
        }
            CancelSelection();
    }


    //вызываем при клике на предмет
    public void OnItemClicked(InventoryData area, ItemInstance item)
    {
        GameLog.LogDebug($"нажали на предмет (area: {area != null}, item: {item != null})");
        if (_selectedItem == null)
        {
            GameLog.LogDebug($"выбраного предмета нет");

            if (item == null) return; // Пустой слот не берем

            _selectedItem = item;
            _selectedInventory = area;
            GameLog.LogDebug($"записали select inventory и select item");

            EventBus.HighlightItem(item, true);

            GameLog.LogDebug($"Взяли: {item._itemData._itemName}");
            return;
        }


        if (_selectedItem == item)
        {
            GameLog.LogDebug($"_selectItem == item");
            CancelSelection();
            return;
        }

        GameLog.LogDebug($"пытаемся переместить предмет (selectInventory: {_selectedInventory != null} , selectitem: {_selectedItem != null} , area: {area != null})");
        bool success = TryMoveItem(_selectedInventory, _selectedItem, area);

        CancelSelection();

        if (!success)
        {
            GameLog.LogInfo("Не удалось переместить (нет места или запрещено).");
        }
    }

    private bool TryMoveItem(InventoryData source, ItemInstance item, InventoryData target)
    {
        GameLog.LogDebug($"вызвали метод TryMoveItem");
        if (source == null || target == null || item == null)
        {
            GameLog.LogDebug($"source: {source == null} ,target: {target == null} , item: {item == null} ");
            return false;
        }
        if(source == target) return false;
        GameLog.LogDebug($"инвентари разные");

        GameLog.LogDebug($"пытаемся добавить предметы в целевой инвентарь");
        int isMoved = target.TryAddItem(item);

        if (isMoved > 0)
        {
            GameLog.LogDebug($"переместили {isMoved} предметов");
            GameLog.LogDebug($"удаляем их с прошлого инвентаря");
            source.TryRemoveItem(item, isMoved);
            return true;
        }

        GameLog.LogDebug($"переместить не удалось");
        return false;
    }

    public void CancelSelection()
    {
        if (_selectedItem != null)
        {
            EventBus.HighlightItem(_selectedItem, false);
        }

        _selectedItem = null;
        _selectedInventory = null;
        GameLog.LogDebug($"выход с драга");
    }



    // В InventoryService
    public void RequestDropSelectedItem()
    {
        // 1. Проверяем, есть ли выбранный предмет
        if (_selectedItem == null)
        {
            GameLog.LogDebug("Нечего выбрасывать.");
            return;
        }

        // 2. Получаем ссылку на игрока (через GameManager)
        Transform playerTransform = CoreScene.Instance.PlayerGameObj.transform;
        if (playerTransform == null)
        {
            GameLog.LogError("Игрок не найден! Некуда выбрасывать.");
            return;
        }

        // 3. Определяем точку спавна (перед игроком)
        Vector3 spawnPos = playerTransform.position + playerTransform.forward * 1.5f;
        ItemInstance ItemToDrop = new ItemInstance(_selectedItem._itemData, _selectedItem._amount);

        // 4. Создаем физический предмет

        // 6. Удаляем из инвентаря
        int amountToDrop = _selectedItem._amount; // Выкидываем всё, что в стаке
        bool removed = _selectedInventory.TryRemoveItem(_selectedItem, amountToDrop);

        if (removed)
        {
            EventBus.RequestSpawnItem(ItemToDrop, spawnPos);
            CancelSelection(); // Снимаем выбор
            GameLog.LogDebug($"Выбросили {ItemToDrop._itemData._itemName} x{amountToDrop} в x:{spawnPos.x} y:{spawnPos.y} z:{spawnPos.z}");
        }
        else
        {
            GameLog.LogError("Не удалось удалить предмет из инвентаря!");
        }
    }
}
