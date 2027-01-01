using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private InputService InputService { get; set; }
    private GameStateMachine GameStateMachine { get; set; }

    [SerializeField] private PopupController _popupController;
    [SerializeField] private InventoryPanelController _inventoryPanelController;
    [SerializeField] private HUDController HUDController;

    private IEntityContext _entityContext;

    private readonly List<IUIPanel> _openWindows = new();
    public bool HasOpenWindows => _openWindows.Count > 0;


    public void Initialize(InputService input, GameStateMachine gameStateMachine)
    {
        if (input != null) InputService = input;
        if(gameStateMachine != null) GameStateMachine = gameStateMachine;

        if (_popupController != null)
            _popupController.Initialize();

        if (_inventoryPanelController != null)
            _inventoryPanelController.Initialize();

        if(HUDController != null)
            HUDController.Initialize();

        Subscribe();
    }

    public void Bind(IEntityContext entityCtx)
    {
        UnBind();
        if(entityCtx == null) return;

        _entityContext = entityCtx;

        var inventory = _entityContext.InventoryData != null ? _entityContext.InventoryData.Inventory : null;
        var equipment = _entityContext.EquipmentDataProvider != null ? _entityContext.EquipmentDataProvider.Equipment : null;

        InventoryUIContext context = new InventoryUIContext(inventory, equipment);
        if (_inventoryPanelController != null)
            _inventoryPanelController.Bind(context);

        if (HUDController != null)
            HUDController.Bind(_entityContext);
    }

    public void UnBind() //дописать
    {
        if (_popupController != null)
            _popupController.CloseAllPopups();

        CloseAll();
        _entityContext = null;
        
        if (_inventoryPanelController != null)
            _inventoryPanelController.UnBind();

        if (HUDController != null)
            HUDController.UnBind();
    }
    

    public void OpenPanel(IUIPanel panel)
    {
        if(panel == null) return;

        _openWindows.Remove(panel);
        _openWindows.Add(panel);

        panel.SetActive(true);
        UpdateGameState();
    }


    public void ClosePanel(IUIPanel panel)
    {
        if(panel == null || !_openWindows.Remove(panel)) return;

        panel.SetActive(false);
        panel.OnClosed();

        UpdateGameState();
    }

    public bool CloseTop(bool onlyIfEscapeAllowed = false)
    {
        for (int i = _openWindows.Count - 1; i >= 0; i--)
        {
            var top = _openWindows[i];
            if (onlyIfEscapeAllowed && !top.ClosesOnEscape) continue;

            _openWindows.RemoveAt(i);
            top.SetActive(false);
            top.OnClosed();

            UpdateGameState();

            return true;
        }
        return false;
    }


    public void CloseAll()
    {
        for (int i = _openWindows.Count - 1; i >= 0; i--)
        {
            var panel = _openWindows[i];
            panel.SetActive(false);
            panel.OnClosed();
        }
        _openWindows.Clear();

        _popupController.CloseAllPopups();

        UpdateGameState();
    }


    public void ToggleInventory()
    {
        if(_inventoryPanelController == null || _entityContext == null) return;

        if (_openWindows.Contains(_inventoryPanelController))
        {
            ClosePanel(_inventoryPanelController);
        }
        else
        {
            _inventoryPanelController.BindContainer(null);
            OpenPanel(_inventoryPanelController);
        }
    }

    public void OpenContainer(InventoryData container)
    {
        if (_inventoryPanelController == null || _entityContext == null || container == null) return;

        _inventoryPanelController.BindContainer(container);
        OpenPanel(_inventoryPanelController);
    }


    private void HandleOpenInteractMenu(Vector2 position, ItemInstance item, InventoryData sourceInventory)
    {
        if (_popupController == null || item?.Data?._actions == null || item.Data._actions.Count == 0)
            return;

        var prefab = CoreScene.Instance != null && CoreScene.Instance._assetsLibrarySO != null
            ? CoreScene.Instance._assetsLibrarySO.UIInteractMenuPrefab
            : null;
        if (prefab == null) return;

        GameObject menuObj = _popupController.OpenPopup(prefab, position);
        if (menuObj == null) return;

        if (menuObj.TryGetComponent(out InteractMenuManager controller))
        {
            var executor = _entityContext != null ? _entityContext.UnitItemAction : null; // или твой геттер UnitItemActions на IEntityContext
            var targetInventory = sourceInventory ?? (_entityContext?.InventoryData?.Inventory);

            controller.Initialize(
                item,
                targetInventory,
                executor,
                onFinished: () => _popupController.ClosePopup()
            );
        }
    }


    private void HandleHUDController(GameState state)
    {
        if (HUDController == null) return;

        if (state == GameState.Gameplay)
            HUDController.SetActive(true);
        else
            HUDController.SetActive(false);
    }


    private void UpdateGameState()
    {
        if (GameStateMachine == null) return;

        GameState current = GameStateMachine.CurrentState;
        if (current == GameState.Menu || current == GameState.Dead || current == GameState.Pause) return;

        GameState targetState = HasOpenWindows ? GameState.UI : GameState.Gameplay;
        
        if(current != targetState)
            GameStateMachine.ChangeState(targetState);
    }


    private void OnEscapePressed()
    {
        if (_popupController.HasOpenPopups)
        {
            _popupController.ClosePopup();
            return;
        }

        CloseTop(onlyIfEscapeAllowed: true);
    }


    private void Subscribe()
    {
        EventBus.OnOpenInteractMenu += HandleOpenInteractMenu;
        EventBus.OnContainerOpened += OpenContainer;

        if (GameStateMachine != null)
        {
            GameStateMachine.OnStateChanged += HandleHUDController;
        }

        if (InputService != null)
        {
            InputService.OnOpenInventory += ToggleInventory;
            InputService.OnClosedWindowPressed += OnEscapePressed;
        }

    }
    
    private void UnSubscribe()
    {
        EventBus.OnOpenInteractMenu -= HandleOpenInteractMenu;
        EventBus.OnContainerOpened -= OpenContainer;

        if (GameStateMachine != null)
        {
            GameStateMachine.OnStateChanged -= HandleHUDController;
        }

        if (InputService != null)
        {
            InputService.OnOpenInventory -= ToggleInventory;
            InputService.OnClosedWindowPressed -= OnEscapePressed;
        }

    }

    private void OnDestroy()
    {
        UnSubscribe();
    }
}
