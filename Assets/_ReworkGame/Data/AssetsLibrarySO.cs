using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "AssetsLibraryOS", menuName = "Architecture/Data/AssetsLibraryOS")]
public class AssetsLibrarySO : ScriptableObject
{
    [Header("Test Mode")]
    public bool _testSceneForGame = false;

    public ItemData testItemData;


    [Header("Player")]
    public GameObject playerPrefab;
    public PlayerConfig _playerConfig;

    [Header("UI")]
    public GameObject UIInteractMenuPrefab;
    public GameObject UIInteractMenuButtonPrefab;

    //временно
    public float _sensivity = 10f;
}
