using System;
using UnityEngine;

public class PlayerBrain : MonoBehaviour, IEntityContext
{
    private InputService _inputService;
    private PlayerData _playerData;

    public GameObject EntityObj {  get; set; }
    public CharacterController _characterController { get; set; }
    public Camera _unitCamera {  get; set; }
    public Transform _unitBody {  get; set; }
    public UnitFacts _unitFacts { get; set; }
    public IUnitStateReader _unitStateReader { get; set; }
    public IUnitStateWriter _unitStateWriter { get; set; }
    public IMotorProvider MotorProvider { get; private set; }
    public UnitItemActions UnitItemAction { get; private set; }
    public IStaminable StaminaSystem { get; private set; }
    public IInputProvider InputProvider => _inputService;
    public IMovementConfig MovementConfig => _playerData._playerRuntimeData;
    public ISpeedStatsProvider SpeedStatsProvider => _playerData._playerRuntimeData;
    public IHeightStatsProvider HeightStatsProvider => _playerData._playerRuntimeData;
    public IJumpStatsProvider JumpStatsProvider => _playerData._playerRuntimeData;
    public IStamineStatsProvider StamineStatsProvider => _playerData._playerRuntimeData;
    public IHealthStatsProvider HealthStatsProvider => _playerData._playerRuntimeData;
    public IInventoryDataProvider InventoryData => _playerData._playerInventory;
    public IAmmoProvider AmmoProvider => _playerData;
    public IEquipmentDataProvider EquipmentDataProvider => _playerData._equipmentData;




    public void Initialize(InputService inputService, PlayerData playerData)
    {
        if (inputService == null || playerData == null)
        {
            GameLog.LogError("Какой то компонент отсутствует");
            return;
        }

        _inputService = inputService;
        _playerData = playerData;


        MotorProvider = GetComponent<IMotorProvider>();
        UnitItemAction = GetComponent<UnitItemActions>();
        StaminaSystem = GetComponent<IStaminable>();
        
        EntityObj = gameObject;
        _characterController = GetComponent<CharacterController>();
        _unitCamera = GetComponentInChildren<Camera>();
        _unitBody = GetComponent<Transform>();


        _unitFacts = new UnitFacts();

        UnitStateStore store = new UnitStateStore();
        _unitStateReader = store;
        _unitStateWriter = store;


        IEntityModule[] modules = GetComponentsInChildren<IEntityModule>();
        foreach (IEntityModule module in modules)
        {
            module.OnEntityInitializer(this);
        }


        Subscribe();

        GameLog.LogInfo("Игрок заспавнился");
    }

    private void Subscribe()
    {
        HealthStatsProvider.OnDead += PlayerDead;
    }

    private void UnSubscriber()
    {
        HealthStatsProvider.OnDead -= PlayerDead;
    }

    private void OnDisable() => UnSubscriber();
    private void OnDestroy() => UnSubscriber();


    private void PlayerDead()
    {
        if (_unitFacts != null)
        {
            _unitFacts.IsLocked = true;
            GameLog.LogInfo($"Игрок умер, движение заблокировано.");
        }
    }
}
