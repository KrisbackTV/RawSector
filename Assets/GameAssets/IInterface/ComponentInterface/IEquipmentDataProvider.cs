using System;

public interface IEquipmentDataProvider
{
    EquipmentType ActiveSlot { get; }
    void ChangeActiveSlot(EquipmentType newSlot);

    ItemInstance ActiveHandItem { get; }
    event Action<ItemInstance> OnActiveItemChanged;
}
