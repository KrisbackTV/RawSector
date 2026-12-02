using UnityEngine;
using UnityEngine.EventSystems;

public class ClickHandler : MonoBehaviour, IPointerClickHandler
{
    public InventoryData _parentObj;

    public void Initialize(InventoryData itemList)
    {
        _parentObj = itemList;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
            EventBus.AreaClicked(_parentObj);
    }
}
