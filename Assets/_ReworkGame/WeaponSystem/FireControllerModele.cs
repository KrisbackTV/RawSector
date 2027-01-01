using UnityEngine;


[RequireComponent(typeof(BallisticsModule))]
public class FireControllerModule : MonoBehaviour, IWeaponModule, IFireModule
{
    private WeaponFacts _facts;
    private BallisticsModule _ballistics;

    private float _fireInterval = 0.15f;
    private int _burstCount = 3;
    private float _burstInterval = 0.08f;

    private float _nextFireTime;
    private int _remainingBurstShots;
    private bool _hasFiredThisPress;

    public void Initialize(IWeaponContext ctx)
    {
        if (ctx == null) return;

        _facts = ctx._weaponFacts;
        _ballistics = GetComponent<BallisticsModule>() ?? GetComponentInChildren<BallisticsModule>();

        var stats = ctx._currentWeaponData?.WeaponModule;
        if (stats != null)
        {
            _fireInterval = stats.gunStats.roundsPerMinute > 0f ? 60f / stats.gunStats.roundsPerMinute : 0.15f;
            _burstCount = Mathf.Max(1, stats.gunStats.burstCount);
            _burstInterval = stats.gunStats._burstDelay > 0f ? stats.gunStats._burstDelay : 0.08f;
        }

        ResetFireState();
    }

    private void Update()
    {
        if (_facts == null || _ballistics == null) return;

        if (_remainingBurstShots > 0)
        {
            if (_facts.IsReloading || _facts.CurrentAmmo <= 0)
            {
                StopBurst();
                _nextFireTime = Time.time + _fireInterval;
                return;
            }

            if (Time.time >= _nextFireTime)
            {
                PerformSingleShot();
                _remainingBurstShots--;

                if (_remainingBurstShots > 0)
                {
                    _facts.IsBursting = true;
                    _nextFireTime = Time.time + _burstInterval;
                }
                else
                {
                    _facts.IsBursting = false;
                    _nextFireTime = Time.time + _fireInterval;
                }
            }
        }
    }

    // Вызывается из WeaponManager при нажатии / удержании кнопки огня
    public void OnTriggerInput()
    {
        if (_facts == null || _ballistics == null) return;
        if (_facts.IsReloading || _remainingBurstShots > 0) return;
        if (Time.time < _nextFireTime) return;

        if (_facts.CurrentFireMode == FireMode.Single && _hasFiredThisPress)
            return;

        GameLog.LogInfo("дерннули FireController");

        if (_facts.CurrentAmmo <= 0)
        {
            GameLog.LogInfo("Нет патронов!");
            return;
        }

        switch (_facts.CurrentFireMode)
        {
            case FireMode.Single:
                _hasFiredThisPress = true;
                _facts.HasFiredThisPress = true;
                PerformSingleShot();
                _nextFireTime = Time.time + _fireInterval;
                break;

            case FireMode.Auto:
                PerformSingleShot();
                _nextFireTime = Time.time + _fireInterval;
                break;

            case FireMode.Burst:
                _hasFiredThisPress = true;
                _facts.HasFiredThisPress = true;
                PerformSingleShot();
                _remainingBurstShots = _burstCount - 1;

                if (_remainingBurstShots > 0)
                {
                    _facts.IsBursting = true;
                    _nextFireTime = Time.time + _burstInterval;
                }
                else
                {
                    _facts.IsBursting = false;
                    _nextFireTime = Time.time + _fireInterval;
                }
                break;
        }
    }

    // Вызывается из WeaponManager при отпускании кнопки огня
    public void OnTriggerReleased()
    {
        _hasFiredThisPress = false;
        if (_facts != null)
            _facts.HasFiredThisPress = false;
    }

    private void PerformSingleShot()
    {
        _ballistics.ExecuteShot();
    }

    private void StopBurst()
    {
        _remainingBurstShots = 0;
        if (_facts != null)
            _facts.IsBursting = false;
    }

    private void ResetFireState()
    {
        StopBurst();
        OnTriggerReleased();
        _nextFireTime = 0f;
    }

    private void OnDisable()
    {
        ResetFireState();
    }
}