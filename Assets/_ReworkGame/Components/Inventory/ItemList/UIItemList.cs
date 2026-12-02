using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIItemList : MonoBehaviour
{
    [NonSerialized] public InventoryData _currentInventory;

    [SerializeField] private GameObject _platePrefab;
    [SerializeField] private ClickHandler _ClickArea;
    [SerializeField] private Transform _childObject;
    [SerializeField] private SetActiveComponent _textEmpty;


    public void UpdateList(InventoryData inventory)
    {
        //CleanObject
        if (_childObject.childCount > 0)
        {
            for (int i = _childObject.childCount - 1; i >= 0; i--)
            {
                Transform child = _childObject.GetChild(i);
                Destroy(child.gameObject);

                _textEmpty.SetActive(true);
            }
        }

        if (inventory == null)
        {
            _currentInventory = null;
            _ClickArea.Initialize(null);
            return;
        }

        _currentInventory = inventory;
        _ClickArea.Initialize(_currentInventory);

        //AddPlateToList
        var list = inventory._itemList;
        if (list == null || list.Count == 0)
        {
            _textEmpty.SetActive(true);
        }
        else
        {
            foreach (ItemInstance item in list)
            {
                var itemPlate = Instantiate(_platePrefab, _childObject.transform);
                var itemPlateScript = itemPlate.GetComponent<ItemPlateScript>();

                if (itemPlateScript != null)
                {
                    itemPlateScript.UpdateView(_currentInventory, item);
                }
            }

            _textEmpty.SetActive(false);
        }
    }
}
