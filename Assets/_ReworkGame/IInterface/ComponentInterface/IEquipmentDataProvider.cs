using System;

public interface IEquipmentDataProvider
{
    EquipmentData Equipment { get; }

    EquipmentType ActiveSlot { get; }
    void ChangeActiveSlot(EquipmentType newSlot);

    ItemInstance ActiveHandItem { get; }
    event Action<ItemInstance> OnActiveItemChanged;
}
