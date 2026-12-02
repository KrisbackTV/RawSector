using UnityEngine;


public class ItemInstance
{
    public ItemData _itemData {  get; private set; }

    public string _itemName => _itemData.name;
    public Sprite _itemSprite => _itemData._itemSprite;


    public int _amount;
    
    public ItemInstance(ItemData item, int count = 1)
    {
        _itemData = item;
        _amount = count;
    }
}
