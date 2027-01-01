using UnityEditorInternal;
using UnityEngine;

public class PlayerData : IAmmoProvider
{
    public InventoryData _playerInventory;
    public EquipmentData _equipmentData;
    public PlayerRuntimeData _playerRuntimeData;

    public PlayerData(PlayerRuntimeData playerStats)
    {
        if (playerStats == null)
        {
            string isPlayerStats = playerStats != null ? "присутствует" : "отсутствует";

            GameLog.LogError($"Какой то из компонентов остутствует (PlayerStats:{isPlayerStats})");
        }

        _playerRuntimeData = playerStats;
        _playerInventory = new InventoryData(20, "Инвентарь", EquipmentType.Noon);

        _equipmentData = new EquipmentData();

        GameLog.LogInfo("Данные игрока (PlayerData) успешно созданны");
    }

    public int TryExtractAmmo(string ammoId, int amount)
    {
        if (_playerInventory == null || amount <= 0) return 0;
            
        int available = _playerInventory.GetItemCount(ammoId);
        if (available <= 0)
        {
            GameLog.LogInfo($"Патронов {ammoId} нет в инвентаре!");
            return 0;
        }

        int amountToExtract = Mathf.Min(available, amount);
        int totalExtracted = 0;

        for (int i = _playerInventory._itemList.Count - 1; i >= 0; i--)
        {
            var item = _playerInventory._itemList[i];

            if (item.Data._id == ammoId)
            {
                int take = Mathf.Min(item.Amount, amountToExtract - totalExtracted);

                // Твой метод удаления
                _playerInventory.TryRemoveItem(item, take);

                totalExtracted += take;

                if (totalExtracted >= amountToExtract) break;
            }
        }

        return totalExtracted;
    }
}
