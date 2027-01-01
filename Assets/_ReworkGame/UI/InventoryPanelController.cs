using UnityEngine;

public class InventoryPanelController : MonoBehaviour, IUIPanel
{
    [SerializeField] private InventoryArea _containerItemArea;
    [SerializeField] private InventoryArea _backpackItemArea;
    [SerializeField] private EquipSlotScript _primaryGunSlot;
    [SerializeField] private EquipSlotScript _secondaryGunSlot;
    [SerializeField] private EquipSlotScript _knifeSlot;
    [SerializeField] private EquipSlotScript _grenadeSlot;
    [SerializeField] private EquipSlotScript _armorSlot;
    [SerializeField] private EquipSlotScript _backpackSlot;
    private CanvasGroup _canvasGroup;
    public bool ClosesOnEscape => true;

    private InventoryData _playerData;
    private EquipmentData _equipmentData;
    private InventoryData _containerData;


    public void Initialize()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        SetActive(false);
    }


    public void Bind(InventoryUIContext ctx)
    {
        UnBind();


        if (ctx != null && ctx._playerData != null)
        {
            InventoryData inventory = ctx._playerData;

            if (_backpackItemArea != null)
            {
                _backpackItemArea.UpdateArea(inventory);
                if(inventory != null)
                    inventory.OnChanged += _backpackItemArea.UpdateArea;
            }

            _playerData = ctx._playerData;
        }
        else
            if (_backpackItemArea != null)
                _backpackItemArea.UpdateArea(null);



        if (ctx != null && ctx._equipmentData != null)
        {
            InventoryData primaryData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.PrimaryGun);
            if (_primaryGunSlot != null)
            {
                _primaryGunSlot.UpdateView(primaryData);
                if(primaryData != null)
                    primaryData.OnChanged += _primaryGunSlot.UpdateView;
            }

            InventoryData secondaryData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.SecondaryGun);
            if (_secondaryGunSlot != null)
            {
                _secondaryGunSlot.UpdateView(secondaryData);
                if (secondaryData != null) 
                    secondaryData.OnChanged += _secondaryGunSlot.UpdateView;
            }

            InventoryData knifeData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.Knife);
            if (_knifeSlot != null)
            {
                _knifeSlot.UpdateView(knifeData);
                if (knifeData != null) 
                    knifeData.OnChanged += _knifeSlot.UpdateView;
            }

            InventoryData grenadeData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.Grenade);
            if (_grenadeSlot != null)
            {
                _grenadeSlot.UpdateView(grenadeData);
                if (grenadeData != null) 
                    grenadeData.OnChanged += _grenadeSlot.UpdateView;
            }

            InventoryData armorData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.Armor);
            if (_armorSlot != null)
            {
                _armorSlot.UpdateView(armorData);
                if (armorData != null) 
                    armorData.OnChanged += _armorSlot.UpdateView;
            }

            InventoryData backpackData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.Backpack);
            if (_backpackSlot != null)
            {
                _backpackSlot.UpdateView(backpackData);
                if (backpackData != null) 
                    backpackData.OnChanged += _backpackSlot.UpdateView;
            }

            _equipmentData = ctx._equipmentData;
        }
        else
        {
            if (_primaryGunSlot != null) _primaryGunSlot.UpdateView(null);
            if (_secondaryGunSlot != null) _secondaryGunSlot.UpdateView(null);
            if (_knifeSlot != null) _knifeSlot.UpdateView(null);
            if (_grenadeSlot != null) _grenadeSlot.UpdateView(null);
            if (_armorSlot != null) _armorSlot.UpdateView(null);
            if (_backpackSlot != null) _backpackSlot.UpdateView(null);
        }
    }

    public void UnBind()
    {

        if (_playerData != null)
        {
            if(_backpackItemArea != null)
                _playerData.OnChanged -= _backpackItemArea.UpdateArea;
            
            _playerData = null;
        }

        if (_equipmentData != null)
        {
            InventoryData primaryData = _equipmentData.GetInventoryForSlot(EquipmentType.PrimaryGun);
            if(primaryData != null) 
                primaryData.OnChanged -= _primaryGunSlot.UpdateView;
            InventoryData secondaryData = _equipmentData.GetInventoryForSlot(EquipmentType.SecondaryGun);
            if (secondaryData != null) 
                secondaryData.OnChanged -= _secondaryGunSlot.UpdateView;
            InventoryData knifeData = _equipmentData.GetInventoryForSlot(EquipmentType.Knife);
            if (knifeData != null) 
                knifeData.OnChanged -= _knifeSlot.UpdateView;
            InventoryData grenadeData = _equipmentData.GetInventoryForSlot(EquipmentType.Grenade);
            if (grenadeData != null) 
                grenadeData.OnChanged -= _grenadeSlot.UpdateView;
            InventoryData armorData = _equipmentData.GetInventoryForSlot(EquipmentType.Armor);
            if (armorData != null) 
                armorData.OnChanged -= _armorSlot.UpdateView;
            InventoryData backpackData = _equipmentData.GetInventoryForSlot(EquipmentType.Backpack);
            if (backpackData != null) 
                backpackData.OnChanged -= _backpackSlot.UpdateView;


            if (_primaryGunSlot != null) _primaryGunSlot.UpdateView(null);
            if (_secondaryGunSlot != null) _secondaryGunSlot.UpdateView(null);
            if (_knifeSlot != null) _knifeSlot.UpdateView(null);
            if (_grenadeSlot != null) _grenadeSlot.UpdateView(null);
            if (_armorSlot != null) _armorSlot.UpdateView(null);
            if (_backpackSlot != null) _backpackSlot.UpdateView(null);
            _equipmentData = null;
        }

    }


    public void BindContainer(InventoryData container)
    {
        UnBindContainer();

        if (container != null)
        {
            if (_containerItemArea != null)
            {
                _containerItemArea.UpdateArea(container);
                container.OnChanged += _containerItemArea.UpdateArea;
            }
            _containerData = container;
        }
        else
        {
            if(_containerItemArea != null) 
                _containerItemArea.UpdateArea(null);
        }
    }

    public void UnBindContainer()
    {
        if (_containerData == null) return;

        if (_containerItemArea != null)
        {
            _containerData.OnChanged -= _containerItemArea.UpdateArea;
            _containerItemArea.UpdateArea(null);
        }

        _containerData = null;
    }




    public void SetActive(bool value)
    {
        if (_canvasGroup == null) return;

        _canvasGroup.alpha = value == true ? 1f : 0f;
        _canvasGroup.blocksRaycasts = value;
        _canvasGroup.interactable = value;
    }

    public void OnClosed()
    {
        UnBindContainer();
    }


    private void OnDestroy()
    {
        UnBind();
        UnBindContainer();
    }
}
