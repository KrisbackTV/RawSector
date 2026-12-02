using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryPanelController : MonoBehaviour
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


    private InventoryData _playerData;
    private EquipmentData _equipmentData;
    private InventoryData _containerData;
    private bool _isOpen = false;


    public void Initialize()
    {
        _canvasGroup = GetComponent<CanvasGroup>();

        SetActive(_isOpen);

        Subscribe();
    }


    public void OpenInventory(InventoryUIContext ctx)
    {
        UnSubscribe();

        if (_isOpen == false)
        {
            if (ctx != null)
            {
                if (ctx._playerData != null)
                {
                    InventoryData inventory = ctx._playerData;

                    if (_backpackItemArea != null)
                    {
                        _backpackItemArea.UpdateArea(inventory);
                        ctx._playerData.OnChanged += _backpackItemArea.UpdateArea;
                    }

                    _playerData = ctx._playerData;
                }
                else
                    if(_backpackItemArea != null)
                        _backpackItemArea.UpdateArea(null);

                if (ctx._equipmentData != null)
                {
                    InventoryData primaryData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.PrimaryGun);
                    if (_primaryGunSlot != null)
                    {
                        _primaryGunSlot.UpdateView(primaryData);
                        primaryData.OnChanged += _primaryGunSlot.UpdateView;
                    }

                    InventoryData secondaryData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.SecondaryGun);
                    if (_secondaryGunSlot != null)
                    {
                        _secondaryGunSlot.UpdateView(secondaryData);
                        secondaryData.OnChanged += _secondaryGunSlot.UpdateView;
                    }

                    InventoryData knifeData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.Knife);
                    if (_knifeSlot != null)
                    {
                        _knifeSlot.UpdateView(knifeData);
                        knifeData.OnChanged += _knifeSlot.UpdateView;
                    }

                    InventoryData grenadeData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.Grenade);
                    if (_grenadeSlot != null)
                    {
                        _grenadeSlot.UpdateView(grenadeData);
                        grenadeData.OnChanged += _grenadeSlot.UpdateView;
                    }

                    InventoryData armorData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.Armor);
                    if (_armorSlot != null)
                    {
                        _armorSlot.UpdateView(armorData);
                        armorData.OnChanged += _armorSlot.UpdateView;
                    }

                    InventoryData backpackData = ctx._equipmentData.GetInventoryForSlot(EquipmentType.Backpack);
                    if (_backpackSlot != null)
                    {
                        _backpackSlot.UpdateView(backpackData);
                        backpackData.OnChanged += _backpackSlot.UpdateView;
                    }

                    _equipmentData = ctx._equipmentData;
                }
                else
                {
                    if(_primaryGunSlot != null) _primaryGunSlot.UpdateView(null);
                    if(_secondaryGunSlot != null) _secondaryGunSlot.UpdateView(null);
                    if (_knifeSlot != null) _knifeSlot.UpdateView(null);
                    if (_grenadeSlot != null) _grenadeSlot.UpdateView(null);
                    if (_armorSlot != null) _armorSlot.UpdateView(null);
                    if (_backpackSlot != null) _backpackSlot.UpdateView(null);
                }


                if (ctx._containerData != null)
                {
                    InventoryData container = ctx._containerData;
                    if (_containerItemArea != null)
                            _containerItemArea.UpdateArea(container);

                    ctx._containerData.OnChanged += _containerItemArea.UpdateArea;
                }
                else
                {
                    _containerItemArea.UpdateArea(null);
                }
            }
            SetActive(true);
        }

        CoreScene.Instance._gameStateMachine.ChangeState(GameState.Inventory);
    }

    public void CloseInventory()
    {
        SetActive(false);
        CoreScene.Instance._gameStateMachine.ChangeState(GameState.Gameplay);
    }


    private void SetActive(bool value)
    {
        if (_canvasGroup == null) return;

        if (!value)
        {
            _canvasGroup.alpha = 0;
            _canvasGroup.interactable = false;

            _isOpen = false;
        }
        else
        {
            _canvasGroup.alpha = 1;
            _canvasGroup.interactable = true;

            _isOpen = true;
        }
    }

    private void Subscribe()
    {
    }

    private void UnSubscribe()
    {
        if (_playerData != null)
                _playerData.OnChanged -= _backpackItemArea.UpdateArea;

        if(_containerData != null)
                _containerData.OnChanged -= _containerItemArea.UpdateArea;
    }

    private void OnDestroy()
    {
        UnSubscribe();
    }
}
