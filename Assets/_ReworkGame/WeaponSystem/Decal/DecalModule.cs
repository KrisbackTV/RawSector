using UnityEngine;

public class DecalModule : MonoBehaviour, IWeaponModule
{
    [Header("Decal Settings")]
    [SerializeField] private GameObject _decalPrefab; // Префаб следа (Quad / Decal)
    [SerializeField] private float _decalLifeTime = 10f; // Сколько живёт дырка
    [SerializeField] private float _decalOffset = 0.01f; // Отступ от поверхности, чтобы не мерцало
    [SerializeField] private bool _parentToHit = true;

    private ItemInstance _currentWeaponData;
    private WeaponFacts _facts;

    public void Initialize(IWeaponContext ctx)
    {
        if (ctx == null) return;

        _currentWeaponData = ctx._currentWeaponData;
        _facts = ctx._weaponFacts;
    }

    public void SpawnDecal(RaycastHit hit)
    {
        if (_decalPrefab == null) return;

        Vector3 position = hit.point + hit.normal * _decalOffset;
        Quaternion rotation = Quaternion.LookRotation(hit.normal);

        GameObject decal = Instantiate(_decalPrefab, position, rotation);

        if (_parentToHit && hit.collider != null)
        {
            decal.transform.SetParent(hit.transform, worldPositionStays: true);
        }

        if (_decalLifeTime > 0f)
        {
            Destroy(decal, _decalLifeTime);
        }
    }
}