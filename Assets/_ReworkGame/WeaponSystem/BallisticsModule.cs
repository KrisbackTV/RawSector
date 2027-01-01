using System;
using UnityEngine;

public class BallisticsModule : MonoBehaviour, IWeaponModule
{
    private WeaponFacts _facts;
    private Camera _camera;
    private DecalModule _decalModule;

    private float _damage = 10f;
    private float _range = 100f;
    private int _fallbackPelletsCount = 1;
    private float _spreadAngle = 0f;

    public Action OnShotExecuted;

    public void Initialize(IWeaponContext ctx)
    {
        if (ctx == null) return;

        _facts = ctx._weaponFacts;
        _camera = ctx._entityCamera;
        _decalModule = GetComponent<DecalModule>() ?? GetComponentInChildren<DecalModule>();

        var stats = ctx._currentWeaponData?.WeaponModule;
        if (stats != null)
        {
            _damage = stats.gunStats.damage;
            _range = stats.gunStats.range;
            _spreadAngle = Mathf.Max(0f, stats.gunStats.spreadAngle);
        }
    }

    public void ExecuteShot()
    {
        if (_facts == null || _camera == null) return;
        if (_facts.CurrentAmmo <= 0) return;

        GameLog.LogInfo("Произведение выстрела");

        // Единая точка списания патрона за 1 выстрел
        int nextAmmo = Mathf.Max(0, _facts.CurrentAmmo - 1);
        _facts.CurrentAmmo = nextAmmo;

        int pelletsCount = ResolvePelletsCount();
        FireHitscanPellets(pelletsCount);

        if (nextAmmo == 0)
            _facts.ClearLoadedAmmo();

        OnShotExecuted?.Invoke();
    }

    private int ResolvePelletsCount()
    {
        AmmoData ammo = _facts?.LoadedAmmoModule;
        if (ammo != null)
            return Mathf.Max(1, ammo.ammoStats.pelletsCount); // замени на своё свойство/поле, если называется иначе

        return Mathf.Max(1, _fallbackPelletsCount);
    }

    private void FireHitscanPellets(int pelletsCount)
    {
        Ray centerRay = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Quaternion baseRotation = Quaternion.LookRotation(centerRay.direction);
        float damagePerPellet = _damage / pelletsCount;

        for (int i = 0; i < pelletsCount; i++)
        {
            Vector3 direction = centerRay.direction;

            if (_spreadAngle > 0f)
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle * _spreadAngle;
                Quaternion spreadRot = Quaternion.Euler(offset.y, offset.x, 0f);
                direction = (baseRotation * spreadRot) * Vector3.forward;
            }

            if (Physics.Raycast(centerRay.origin, direction, out RaycastHit hit, _range))
            {
                IDamagable target = hit.collider.GetComponent<IDamagable>()
                    ?? hit.collider.GetComponentInParent<IDamagable>();

                if (target != null)
                    target.TakeDamage(new DamageInfo(damagePerPellet, DamageType.Kinetic));

                if (_decalModule != null)
                {
                    _decalModule.SpawnDecal(hit);
                    GameLog.LogInfo("спавн декали");
                }
                else
                {
                    GameLog.LogInfo("декаль модуль отсутствует");
                }
            }
        }
    }
}