using System;
using System.Collections.Generic;
using UnityEngine;

public interface IInventoryDataProvider
{
    InventoryData Inventory { get; }
    event Action<InventoryData> OnChanged;
}
