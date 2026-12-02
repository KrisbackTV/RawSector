using TMPro;
using UnityEngine;

public class InventoryArea : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameContainer;
    [SerializeField] private UIItemList _containerList;

    public void UpdateArea(InventoryData inventory)
    {
        if (inventory != null)
        {
            //обновление плашки
            _nameContainer.text = inventory._containerName.ToString();

            //обновление списка
            _containerList.UpdateList(inventory);
        }
        else
        {
            //обновление плашки
            _nameContainer.text = " ";

            //обновление списка
            _containerList.UpdateList(inventory);
        }
    }
}
