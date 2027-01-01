using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUIContext
{
    public InventoryData _playerData;
    public EquipmentData _equipmentData;

    public InventoryUIContext(InventoryData playerData, EquipmentData equipmentData)
    {
        _playerData = playerData;
        _equipmentData = equipmentData;
    }
}
