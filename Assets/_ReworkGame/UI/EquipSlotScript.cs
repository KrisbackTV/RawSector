using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipSlotScript : MonoBehaviour, IPointerClickHandler
{
    [NonSerialized] public InventoryData _inventoryArea;
    [NonSerialized] public ItemInstance _currentItem;

    [SerializeField] private bool _isItemImage;
    [SerializeField] private Image _itemImage;

    [SerializeField] private bool _isStrip;
    [SerializeField] private GameObject _strip;

    [SerializeField] private bool _isItemType;
    [SerializeField] private TextMeshProUGUI _itemType;

    [SerializeField] private bool _isItemName;
    [SerializeField] private TextMeshProUGUI _itemName;

    [SerializeField] private bool _isItemAmount;
    [SerializeField] private TextMeshProUGUI _itemAmount;

    [SerializeField] private bool _isItemWeight;
    [SerializeField] private TextMeshProUGUI _itemWeight;

    [SerializeField] private bool _isItemStrenght;
    [SerializeField] private TextMeshProUGUI _itemStrenght;

    [SerializeField] private bool _isItemAmmo;
    [SerializeField] private TextMeshProUGUI _itemAmmo;

    [SerializeField] private bool _isHighlightImage;
    [SerializeField] private GameObject _highlightImage;


    private void OnValidate()
    {
        if (_itemImage != null)
            _itemImage.gameObject.SetActive(_isItemImage);

        if (_itemType != null)
            _itemType.gameObject.SetActive(_isItemType);

        if (_strip != null)
            _strip.gameObject.SetActive(_isStrip);
        
        if (_itemName != null)
            _itemName.gameObject.SetActive(_isItemName);
        
        if (_itemAmount != null)
            _itemAmount.gameObject.SetActive(_isItemAmount);

        if (_itemWeight != null)
            _itemWeight.gameObject.SetActive(_isItemWeight);
        
        if(_itemStrenght != null)
            _itemStrenght.gameObject.SetActive(_isItemStrenght);

        if (_itemAmmo != null)
            _itemAmmo.gameObject.SetActive(_isItemAmmo);
    }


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

        if (_itemImage != null && _currentItem != null && _currentItem._itemSlotSprite != null)
        {
            _itemImage.color = Color.white;
            _itemImage.sprite = _currentItem._itemSlotSprite;
        }
        else if(_itemImage != null)
        {
            _itemImage.color = new Color(0, 0, 0, 0);
            _itemImage.sprite = null;
        }

        if (_itemType != null && _currentItem != null && _currentItem.EquippableModule != null && _currentItem.EquippableModule._equipmentType != EquipmentType.Noon)
        {
            string typeName = "NoonType";

            switch (_currentItem.EquippableModule._equipmentType)
            {
                case EquipmentType.PrimaryGun:
                    typeName = "Автоматическая винтовка";
                    break;

                case EquipmentType.SecondaryGun:
                    typeName = "Пистолет";
                    break;

                case EquipmentType.Knife:
                    typeName = "Ножик";
                    break;

                case EquipmentType.Grenade:
                    typeName = "Граната";
                    break;

                case EquipmentType.Armor:
                    typeName = "Броня";
                    break;

                case EquipmentType.Backpack:
                    typeName = "Рюкзак";
                    break;

                case EquipmentType.Noon:
                    typeName = "NoonType";
                    break;
            }

            _itemType.text = typeName;
        }
        else if (_itemType != null)
        {
            _itemType.text = " ";
        }

        if (_itemName != null && _currentItem != null && _currentItem._itemName != null)
        {
            _strip.SetActive(true);
            _itemName.text = _currentItem._itemName;
        }
        else if (_itemName != null)
        {
            _strip.SetActive(false);
            _itemName.text = " ";
        }

        if (_itemAmount != null && _currentItem != null && _currentItem.Amount > 1)
        {
            _itemAmount.text = $"x{_currentItem.Amount.ToString()}";
        }
        else if (_itemAmount != null)
        {
            _itemAmount.text = " ";
        }

        if (_itemWeight != null && _currentItem != null && _currentItem.GetTotalWeight() >= 0)
        {
            _itemWeight.text = $"{_currentItem.GetTotalWeight()}kg";
        }
        else if (_itemWeight != null)
        {
            _itemWeight.text = " ";
        }

        if (_itemStrenght != null && _currentItem != null && _currentItem.Durability >= 0)
        {
            _itemStrenght.text = $"{_currentItem.Durability}%";
        }
        else if (_itemStrenght != null)
        {
            _itemStrenght.text = " ";
        }

        if (_itemAmmo != null && 
            _currentItem != null && 
            _currentItem.WeaponModule != null && 
            _currentItem.WeaponModule.gunStats.compatibleAmmo != null)
        {
            string itemCaliber = "Noon";
            var ammoModule = _currentItem.WeaponModule.gunStats.compatibleAmmo.TryGetModule<AmmoData>(out var module);

            switch (module.ammoStats.ammoCaliber)
            {
                case AmmoCaliber.Cal_9mm:
                    itemCaliber = "9mm";
                    break;
                case AmmoCaliber.Cal_12mm:
                    itemCaliber = "12mm";
                    break;
                case AmmoCaliber.Cal_545mm:
                    itemCaliber = "5.45mm";
                    break;
                case AmmoCaliber.Cal_556mm:
                    itemCaliber = "5.56mm";
                    break;
                case AmmoCaliber.Cal_762mm:
                    itemCaliber = "7.62mm";
                    break;
            }

            _itemAmmo.text = $"{_currentItem.CurrentAmmo}/{_currentItem.WeaponModule.gunStats.maxAmmo}\n{itemCaliber}";
        }
        else if (_itemAmmo != null)
        {
            _itemAmmo.text = " ";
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
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            eventData.Use();
            EventBus.ItemClicked(_inventoryArea, _currentItem);
            GameLog.LogDebug($"inventoryarea: {_inventoryArea != null}, currentitem: {_currentItem != null}");
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            EventBus.OpenInteractMenu(eventData.position, _currentItem, _inventoryArea);
        }
        else
        {

        }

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
