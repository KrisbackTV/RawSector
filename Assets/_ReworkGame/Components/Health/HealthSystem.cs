using System;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamagable, IEntityModule
{
    [Header("Regeneration")]
    [SerializeField] private bool _regenEnabled = true;

    private UnitFacts _unitFacts;
    private IHealthStatsProvider _healthStatsProvider;
    private readonly List<DamageInfo> _damageLog = new List<DamageInfo>();

    private float _regenDelayTimer;

    public event Action<DamageInfo> OnDamageReceived;
    public event Action<DamageInfo> OnDeath;

    public bool IsRegenEnabled
    {
        get => _regenEnabled;
        set => _regenEnabled = value;
    }

    public void OnEntityInitializer(IEntityContext context)
    {
        if (context == null) return;

        _unitFacts = context._unitFacts;
        _healthStatsProvider = context.HealthStatsProvider;
        _regenDelayTimer = 0f;
    }

    private void Update()
    {
        if (!_regenEnabled) return;
        ProcessRegen(Time.deltaTime);
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        if (_healthStatsProvider == null || _healthStatsProvider.CurrentHealth <= 0f) return;

        DamageInfo finalDamage = ModifyDamageThroughModules(damageInfo);

        float newHealth = _healthStatsProvider.CurrentHealth - finalDamage.RawAmount;
        _healthStatsProvider.UpdateHealth(newHealth);

        _damageLog.Add(finalDamage);
        if (_damageLog.Count > 20) _damageLog.RemoveAt(0);

        ResetRegenDelay(finalDamage);
        OnDamageReceived?.Invoke(finalDamage);

        if (_healthStatsProvider.CurrentHealth <= 0f)
        {
            OnDeath?.Invoke(finalDamage);
        }
    }

    public void ProcessRegen(float deltaTime)
    {
        if (!_regenEnabled || _healthStatsProvider == null) return;

        float currentHealth = _healthStatsProvider.CurrentHealth;
        if (currentHealth >= _healthStatsProvider.MaxHealth || currentHealth <= 0f)
        {
            return;
        }

        if (_regenDelayTimer > 0f)
        {
            _regenDelayTimer -= deltaTime;
            return;
        }

        float regenAmount = _healthStatsProvider.HealthRegenRate * deltaTime;
        float targetHealth = Mathf.Min(_healthStatsProvider.MaxHealth, currentHealth + regenAmount);

        _healthStatsProvider.UpdateHealth(targetHealth);
    }

    public void SetRegenDelay(float seconds)
    {
        _regenDelayTimer = Mathf.Max(0f, seconds);
    }

    private void ResetRegenDelay(DamageInfo damageInfo)
    {
        if (_healthStatsProvider == null) return;
        _regenDelayTimer = _healthStatsProvider.HealthRegenDelay;
    }

    private DamageInfo ModifyDamageThroughModules(DamageInfo damageInfo)
    {
        // Здесь надо модифицировать!!! Дописать проверку модулей
        return damageInfo;
    }

    public IReadOnlyList<DamageInfo> GetDamageLog() => _damageLog;
}