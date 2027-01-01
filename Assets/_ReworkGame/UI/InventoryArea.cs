using TMPro;
using UnityEngine;

public class InventoryArea : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameContainer;
    [SerializeField] private TextMeshProUGUI _CountSlot;
    [SerializeField] private UIItemList _containerList;

    public void UpdateArea(InventoryData inventory)
    {
        if (inventory != null)
        {
            //обновление плашки
            _nameContainer.text = inventory._containerName.ToString();
            _CountSlot.text = $"{inventory._itemList.Count} / {inventory._maxSlots}";

            //обновление списка
            _containerList.UpdateList(inventory);
        }
        else
        {
            //обновление плашки
            _nameContainer.text = " ";
            _CountSlot.text = " ";

            //обновление списка
            _containerList.UpdateList(inventory);
        }
    }
}
