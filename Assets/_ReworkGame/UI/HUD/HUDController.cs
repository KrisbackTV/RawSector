using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private StatusBar _statusBar;

    private CanvasGroup _canvasGroup;

    private IHealthStatsProvider _healthStatsProvider;
    private IStamineStatsProvider _stamineStatsProvider;
    private IEquipmentDataProvider _equipmentProvider;
    private ItemInstance _itemForHand;
    private InventoryData _backpack;


    public void Initialize()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        SetActive(false);
    }

    public void Bind(IEntityContext entityCtx)
    {
        UnBind();

        if (entityCtx == null) return;

        if (entityCtx.HealthStatsProvider != null)
        {
            _healthStatsProvider = entityCtx.HealthStatsProvider;
            if (_statusBar != null)
            {
                _statusBar.HealthUpdate(_healthStatsProvider.CurrentHealth, _healthStatsProvider.MaxHealth);
                _healthStatsProvider.OnHealthChanged += _statusBar.HealthUpdate;
            }
        }

        if (entityCtx.StamineStatsProvider != null)
        {
            _stamineStatsProvider = entityCtx.StamineStatsProvider;
            if (_statusBar != null)
            {
                _statusBar.StaminaUpdate(_stamineStatsProvider.CurrentStamina, _stamineStatsProvider.MaxStamina);
                _stamineStatsProvider.OnStaminaChanged += _statusBar.StaminaUpdate;
            }
        }

        if (entityCtx.InventoryData != null)
        {
            _backpack = entityCtx.InventoryData.Inventory;
            if (_backpack != null)
                _backpack.OnChanged += HandleBackpackChanged;
        }

        if (entityCtx.EquipmentDataProvider != null)
        {
            _equipmentProvider = entityCtx.EquipmentDataProvider;
            _equipmentProvider.OnActiveItemChanged += HandleActiveItemChanged;
            HandleActiveItemChanged(_equipmentProvider.ActiveHandItem);
        }
        else
        {
            HandleBackpackChanged(_backpack);
        }
    }

    public void UnBind()
    {
        if (_equipmentProvider != null)
        {
            _equipmentProvider.OnActiveItemChanged -= HandleActiveItemChanged;
            _equipmentProvider = null;
        }

        if (_healthStatsProvider != null)
        {
            if (_statusBar != null)
            {
                _healthStatsProvider.OnHealthChanged -= _statusBar.HealthUpdate;
                _statusBar.HealthUpdate(0, 100);
            }
            _healthStatsProvider = null;
        }

        if (_stamineStatsProvider != null)
        {
            if( _statusBar != null)
            {
                _stamineStatsProvider.OnStaminaChanged -= _statusBar.StaminaUpdate;
                _statusBar.StaminaUpdate(0, 100);
            }
            _stamineStatsProvider = null;
        }

        if (_itemForHand != null)
        {
            if (_statusBar != null)
            {
                _itemForHand.OnChange -= _statusBar.UpdateGunInfo;
                _statusBar.UpdateGunInfo(null);
            }
            _itemForHand = null;
        }

        if (_backpack != null)
        {
            _backpack.OnChanged -= HandleBackpackChanged;
            if (_statusBar != null)
                _statusBar.UpdateReservAmmoCount(" ");
            _backpack = null;
        }
    }

    private void HandleActiveItemChanged(ItemInstance newItem)
    {
        if (_itemForHand != null && _statusBar != null)
            _itemForHand.OnChange -= _statusBar.UpdateGunInfo;

        _itemForHand = newItem;

        if (_statusBar != null)
            _statusBar.UpdateGunInfo(_itemForHand);

        if (_itemForHand != null && _statusBar != null)
            _itemForHand.OnChange += _statusBar.UpdateGunInfo;

        HandleBackpackChanged(_backpack);
    }

    private void HandleBackpackChanged(InventoryData backpack)
    {
        if (_statusBar == null) return;

        if (_itemForHand?.WeaponModule?.gunStats.compatibleAmmo == null || backpack == null)
        {
            _statusBar.UpdateReservAmmoCount(" ");
            return;
        }

        string ammoId = _itemForHand.WeaponModule.gunStats.compatibleAmmo._id;
        _statusBar.UpdateReservAmmoCount(backpack.GetItemCount(ammoId).ToString());
    }

    public void SetActive(bool value)
    {
        if (_canvasGroup == null) return;

        _canvasGroup.alpha = value == true ? 1f : 0f;
        _canvasGroup.blocksRaycasts = value;
        _canvasGroup.interactable = value;
    }
}
