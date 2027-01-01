using System;
using UnityEngine;

public class InteractMenuManager : MonoBehaviour
{
    private ItemInstance _currentItem;
    private InventoryData _sourceInventory;
    private UnitItemActions _executor;
    private Action _onFinished;

    public void Initialize(ItemInstance item, InventoryData sourceInventory, UnitItemActions executor, Action onFinished)
    {
        _currentItem = item;
        _sourceInventory = sourceInventory;
        _executor = executor;
        _onFinished = onFinished;


        GameLog.LogDebug($"Вызвана инициализация кнопки");
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        if (item?.Data?._actions == null) return;

        var prefab = CoreScene.Instance._assetsLibrarySO.UIInteractMenuButtonPrefab;
        if (prefab == null) return;

        for (int i = 0; i < item.Data._actions.Count; i++)
        {
            var action = item.Data._actions[i];
            var buttonObj = Instantiate(prefab, transform);

            if (buttonObj.TryGetComponent<interactMenuButton>(out var button))
            {
                string label = action switch
                {
                    ItemActionType.Drop => "Drop",
                    ItemActionType.Equip => "Equip",
                    _ => action.ToString()
                };

                button.InitializeButton(label, action, OnActionSelected); //редактировать инцииализацию кнопки
            }
        }
    }

    private void OnActionSelected(ItemActionType action)
    {
        if (_executor != null && _currentItem != null)
        {
            _executor.TryExecute(action, _currentItem, _sourceInventory);
        }

        _onFinished?.Invoke();
    }
}

