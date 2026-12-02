using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUIContext
{
    public InventoryData _playerData;
    public EquipmentData _equipmentData;
    public InventoryData _containerData;

    public InventoryUIContext(InventoryData playerData, EquipmentData equipmentData, InventoryData containerData)
    {
        _playerData = playerData;
        _equipmentData = equipmentData;
        _containerData = containerData;
    }
}
