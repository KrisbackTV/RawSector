using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class CoreScene : MonoBehaviour
{

    public static CoreScene Instance { get; private set; }


    [SerializeField] public bool LoadTestScene;
    [SerializeField] public AssetsLibrarySO _assetsLibrarySO;

    [SerializeField] public SceneLoader _sceneLoader;
    [SerializeField] public UIManager _uiManager;
    [SerializeField] public WorldItemFactory _worldItemFactory;
    [NonSerialized] public GameStateMachine _gameStateMachine;
    [NonSerialized] public InputService _inputService;
    [NonSerialized] public InventoryService _inventoryService;
    [NonSerialized] public PlayerData _playerData;
    public GameObject PlayerGameObj => _playerSpawner._currentPlayer;
    [NonSerialized] public PlayerSpawner _playerSpawner;
    [NonSerialized] public LocationCore CurrentLocationCore;



    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    private async void Start()
    {

        _playerData = new PlayerData(new PlayerRuntimeData(_assetsLibrarySO._playerConfig));

        _gameStateMachine = new GameStateMachine();
        _inputService = new InputService();
        _inputService.Initialize();
        _inventoryService = new InventoryService(_inputService, _playerData._equipmentData, _playerData._playerInventory);

        if (_uiManager != null)
            _uiManager.Initialize(_inputService, _gameStateMachine);

        _playerSpawner = new PlayerSpawner(_assetsLibrarySO.playerPrefab, _inputService, _playerData, _uiManager);


        if (LoadTestScene)
        {
            await _sceneLoader.LoadLocation("TestLocation");
        }

        GameObject locationCore = GameObject.Find("CoreLocation");
        if (locationCore != null)
        {
            CurrentLocationCore = null;

            var locationCoreScript = locationCore.GetComponent<LocationCore>();
            if (locationCoreScript != null)
            {
                CurrentLocationCore = locationCoreScript;
                GameLog.LogDebug($"Найден Core сцены");
            }
        }
        else
        {
            GameLog.LogDebug($"Core сцены НЕ найден");
            return;
        }


        if (CurrentLocationCore != null)
        {
            CurrentLocationCore.Initialize();
        }






        PlayerSpawnPoint pointForSpawn = null;
        foreach (PlayerSpawnPoint point in CurrentLocationCore._pointList)
        {
            if (point.PointName == "spawn")
            {
                pointForSpawn = point;
            }
        }

        if (pointForSpawn != null)
        {
            _playerSpawner.RespawnPlayer(pointForSpawn);
            CoreScene.Instance._gameStateMachine.ChangeState(GameState.Gameplay);
        }
    }
}
