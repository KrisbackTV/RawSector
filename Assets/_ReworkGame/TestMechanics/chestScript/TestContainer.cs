using UnityEngine;

public class TestContainer : MonoBehaviour, IInteractable
{
    public AssetsLibrarySO _assetsLibrarySO;
    
    
    public InventoryData _containerData;


    private void Start()
    {
        _containerData = new InventoryData(10, "Контейнер", EquipmentType.Noon);

        for (int i = 0; i < 29; i++)
        {
            ItemInstance item = new ItemInstance(_assetsLibrarySO.testItemData);
            _containerData.TryAddItem(item);
        }
    }


    public void Interact(GameObject interactor)
    {
        EventBus.OpenContainer(_containerData);
    }

    public string GetInteractText()
    {
        return ("chest");
    }
}
