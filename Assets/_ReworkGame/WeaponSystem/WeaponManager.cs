using UnityEngine;

public class WeaponManager : MonoBehaviour, IWeaponContext
{
    private IInputProvider _inputProvider;
    public WeaponFacts _weaponFacts { get; private set; }
    public Camera _entityCamera {  get; private set; }
    public IAmmoProvider _ammoProvider { get; private set; }

    public ItemInstance _currentWeaponData { get; private set; }

    private IFireModule _fireModule;
    private IReloadModule _reloadModule;


    public void Initialize(IEntityContext eCtx, ItemInstance itemData)
    {
        if (eCtx == null || itemData == null)
        {
            GameLog.LogWarning("WeaponManager.Initialize: пустой контекст или itemData");
            return;
        }

        UnSubscribe();

        GameLog.LogInfo($"инициализация оружия");

        //инициализация
        _currentWeaponData = itemData;
        _inputProvider = eCtx.InputProvider;
        _entityCamera = eCtx._unitCamera;
        _ammoProvider = eCtx.AmmoProvider;
        _weaponFacts = new WeaponFacts(itemData);

        _fireModule = GetComponent<IFireModule>() ?? GetComponentInChildren<IFireModule>();
        _reloadModule = GetComponent<IReloadModule>() ?? GetComponentInChildren<IReloadModule>();

        if (_inputProvider != null)
            Subscribe();
        else
            GameLog.LogInfo($"inputProvider == null");

        IWeaponModule[] modules = GetComponentsInChildren<IWeaponModule>();
        foreach (IWeaponModule module in modules)
        {
            module.Initialize(this);
        }
    }

    private void HandleAttackPressed(bool isFire)
    {
        if (_weaponFacts == null) return;

        _weaponFacts.IsFiring = isFire;

        if (!isFire)
        {
            _fireModule?.OnTriggerReleased();
            GameLog.LogDebug($"Отпущен курок");
        }
    }

    private void HandleScopePressed(bool isAiming)
    {
        if (_weaponFacts == null) return;

        _weaponFacts.IsAiming = isAiming;
    }

    private void HandleReloadPressed()
    {
        _reloadModule?.StartReload();
    }

    private void Update()
    {
        if (_fireModule == null || _weaponFacts == null) return;


        if(_weaponFacts.IsFiring && !_weaponFacts.IsReloading)
            _fireModule?.OnTriggerInput();
    }

    private void Subscribe()
    {
        if (_inputProvider == null) return;

        _inputProvider.OnAttackPressed += HandleAttackPressed;
        _inputProvider.OnScopePressed += HandleScopePressed;
        _inputProvider.OnReloadPressed += HandleReloadPressed;
    }

    private void UnSubscribe()
    {
        if (_inputProvider == null) return;
        
        _inputProvider.OnAttackPressed -= HandleAttackPressed;
        _inputProvider.OnScopePressed -= HandleScopePressed;
        _inputProvider.OnReloadPressed -= HandleReloadPressed;
    }

    private void OnDestroy()
    {
        UnSubscribe();
    }
}
