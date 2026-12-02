using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemPlateScript : MonoBehaviour, IPointerClickHandler
{
    [NonSerialized] public InventoryData _inventoryArea;
    [NonSerialized] public ItemInstance _currentItem;

    [SerializeField] private Image _itemImage;
    [SerializeField] private TextMeshProUGUI _itemName;
    [SerializeField] private TextMeshProUGUI _itemCount;
    [SerializeField] private GameObject _highlightImage;

    public void UpdateView(InventoryData area, ItemInstance item)
    {
        if(area == null || item == null) return;

        _inventoryArea = area;
        _currentItem = item;
        _highlightImage.SetActive(false);


        if (_itemImage != null && item._itemSprite != null)
        {
            _itemImage.sprite = item._itemSprite;
        }

        if (_itemName != null && item._itemName != "")
        {
            _itemName.text = item._itemName;
        }

        if (_itemCount != null && item._amount > 1)
        {
            _itemCount.text = $"x{item._amount.ToString()}";
        }
        else if (_itemCount != null)
        {
            _itemCount.text = "";
        }
    }

    private void HandleHighlight(ItemInstance item, bool isSelected)
    {
        if (_currentItem == item)
        {
            if (isSelected)
            {
                if (_highlightImage != null) _highlightImage.SetActive(true);
                GameLog.LogDebug($"highlight true");
            }
            else
            {
                if (_highlightImage != null) _highlightImage.SetActive(false);
                GameLog.LogDebug($"highlight false");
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
        if(_highlightImage != null)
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
