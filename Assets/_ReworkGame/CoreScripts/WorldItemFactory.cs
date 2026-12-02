using NUnit.Framework.Internal.Execution;
using UnityEngine;

public class WorldItemFactory : MonoBehaviour
{

    private void Start()
    {
        EventBus.OnSpawnItemRequested += SpawnItem;
    }

    private void OnDestroy()
    {
        EventBus.OnSpawnItemRequested -= SpawnItem;
    }

    private void SpawnItem(ItemInstance item, Vector3 position)
    {
        if (item == null || item._itemData._worldPrefab == null)
        {
            GameLog.LogError("Фабрика: нет данных предмета или префаба!");
            return;
        }

        // Создаем объект в мире
        GameObject spawnedObj = Instantiate(item._itemData._worldPrefab , position, Quaternion.identity);

        // Передаем данные в компонент предмета
        var worldItem = spawnedObj.GetComponent<ItemWorld>();
        if (worldItem != null)
        {
            worldItem.Initialize(item);
        }
        else
        {
            GameLog.LogError("На префабе нет компонента WorldItem!");
        }
    }
}