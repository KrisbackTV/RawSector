using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipSlotScript : MonoBehaviour, IPointerClickHandler
{
    [NonSerialized] public InventoryData _inventoryArea;
    [NonSerialized] public ItemInstance _currentItem;

    [SerializeField] private Image _itemImage;
    [SerializeField] private TextMeshProUGUI _itemName;
    [SerializeField] private TextMeshProUGUI _itemCount;
    [SerializeField] private GameObject _highlightImage;

    public void UpdateView(InventoryData area)
    {

        if (area != null)
        {
            _inventoryArea = area;
            _currentItem = area._itemList.Count > 0 ? area._itemList[0] : null;
        }
        else
        {
            _inventoryArea = null;
            _currentItem = null;
        }

        _highlightImage.SetActive(false);

        if (_itemImage != null && _currentItem != null && _currentItem._itemSprite != null)
        {
            GameLog.LogDebug($"item sprite != null, обновление фото");
            _itemImage.color = Color.white;
            _itemImage.sprite = _currentItem._itemSprite;
        }
        else if(_itemImage != null)
        {
            GameLog.LogDebug($"item sprite == null, но ImageComponent != null, обновление фото");
            _itemImage.color = new Color(0, 0, 0, 0);
            _itemImage.sprite = null;
        }


        if (_itemName != null && _currentItem != null && _currentItem._itemName != null)
        {
            GameLog.LogDebug($"item Name != null, обновление Имени");
            _itemName.text = _currentItem._itemName;
        }
        else if(_itemName != null)
        {
            _itemName.text = " ";
            GameLog.LogDebug($"item Name == null, но NameComponent != null, обновление имени");
        }


        if (_itemCount != null && _currentItem != null && _currentItem._amount > 1)
        {
            GameLog.LogDebug($"item Count != null, обновление Кол-ва");
            _itemCount.text = $"x{_currentItem._amount.ToString()}";
        }
        else if (_itemCount != null)
        {
            _itemCount.text = " ";
            GameLog.LogDebug($"item Count == null, но CountComponent != null, обновление Кол-ва");
        }
    }

    private void HandleHighlight(ItemInstance item, bool isSelected)
    {
        if (_currentItem == item)
        {
            if (isSelected)
            {
                if (_highlightImage != null) _highlightImage.SetActive(true);
            }
            else
            {
                if (_highlightImage != null) _highlightImage.SetActive(false);
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        eventData.Use();
        EventBus.ItemClicked(_inventoryArea, _currentItem);
        GameLog.LogDebug($"inventoryarea: {_inventoryArea != null}, currentitem: {_currentItem != null}");
    }

    private void Start()
    {
        if (_highlightImage != null)
            _highlightImage.SetActive(false);

        Subscribe();
    }

    private void Subscribe()
    {
        EventBus.OnItemHighlightChanged += HandleHighlight;
    }

    private void UnSubscribe()
    {
        EventBus.OnItemHighlightChanged -= HandleHighlight;
    }

    private void OnDestroy()
    {
        UnSubscribe();
    }
}
