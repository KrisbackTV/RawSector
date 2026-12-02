using UnityEngine;

public class ItemToHandVisualizer : MonoBehaviour, IEntityModule
{
    [SerializeField] private Transform _handPoint;

    private IEquipmentDataProvider _equipmentDataProvider;
    private GameObject _currentItemToHand;




    public void OnEntityInitializer(IEntityContext context)
    {
        if (context == null) return;

        _equipmentDataProvider = context.EquipmentDataProvider;

        EquipItemVisual(_equipmentDataProvider.ActiveHandItem);
        Subscribe();
    }


    public void EquipItemVisual(ItemInstance item)
    {
        ClearHand();

        if (item == null || item._itemData == null || item._itemData._equipmentPrefab == null) return;

        _currentItemToHand = Instantiate(item._itemData._equipmentPrefab, _handPoint);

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
