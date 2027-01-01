using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;
public enum ItemType
{
    Item,
    Ammo,
    Gun,
    Knife,
    Grenade,
    Armor,
    Backpack
}

public enum ItemActionType
{
    Drop,
    Use,
    Equip
}


[CreateAssetMenu(fileName = "ItemData", menuName = "ItemData/ItemData")]
public class ItemData : ScriptableObject
{

    [Header("Данные о предмете")]
    public string _id;
    public string _itemName = "Новый предмет";
    public float _weight = 1f;
    public ItemType _type = ItemType.Item;


    [Header("Доступные действия")]
    public List<ItemActionType> _actions = new();

    [Header("Данные для визуала")]
    public Sprite _itemSlotSprite;
    public Sprite _itemInventorySprite;
    public GameObject _worldPrefab;
    public GameObject _equipmentPrefab;


    [Header("Модули предмета")]
    [SerializeReference] private List<ItemModule> _modules = new();


    public bool TryGetModule<T>(out T module) where T : ItemModule
    {
        for (int i = 0; i < _modules.Count; i++)
        {
            if (_modules[i] is T typed)
            {
                module = typed;
                return true;
            }
        }

        module = null;
        return false;
    }

    public bool HasModule<T>() where T : ItemModule => TryGetModule<T>(out _);


#if UNITY_EDITOR
    private void OnValidate()
    {
        if (string.IsNullOrEmpty(_id))
        {
            _id = System.Guid.NewGuid().ToString();
        }
    }

    [ContextMenu("Перегенерировать ID")]
    private void RegenerateId()
    {
        _id = System.Guid.NewGuid().ToString();
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif

}
