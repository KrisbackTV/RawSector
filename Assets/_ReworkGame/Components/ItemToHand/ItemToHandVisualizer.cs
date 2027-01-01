using UnityEngine;

public class ItemToHandVisualizer : MonoBehaviour, IEntityModule
{
    [SerializeField] private Transform _handPoint;


    private IEntityContext entityContext;

    private IEquipmentDataProvider _equipmentDataProvider;
    private IInputProvider _inputProvider;
    private Camera _entityCamera;

    private GameObject _currentItemToHand;




    public void OnEntityInitializer(IEntityContext context)
    {
        if (context == null) return;

        entityContext = context;

        _equipmentDataProvider = context.EquipmentDataProvider;
        _inputProvider = context.InputProvider;
        _entityCamera = context._unitCamera;

        EquipItemVisual(_equipmentDataProvider.ActiveHandItem);
        Subscribe();
    }


    public void EquipItemVisual(ItemInstance item)
    {
        ClearHand();

        if (item == null || item.Data == null || item.Data._equipmentPrefab == null) return;

        _currentItemToHand = Instantiate(item.Data._equipmentPrefab, _handPoint);

        //затычка
        WeaponManager weaponManager = _currentItemToHand.GetComponent<WeaponManager>();
        if (weaponManager != null) weaponManager.Initialize(entityContext, item);
        else GameLog.LogInfo($"Manager не найден");

        _currentItemToHand.transform.localPosition = Vector3.zero;
        _currentItemToHand.transform.localRotation = Quaternion.identity;
    }

    public void ClearHand()
    {
        if (_currentItemToHand != null)
        {
            Destroy(_currentItemToHand);
            _currentItemToHand = null;
        }
    }

    private void Subscribe()
    {
        _equipmentDataProvider.OnActiveItemChanged += EquipItemVisual;
    }

    private void UnSubscribe()
    {
        _equipmentDataProvider.OnActiveItemChanged -= EquipItemVisual;
    }

    private void OnDestroy() => UnSubscribe();
}
