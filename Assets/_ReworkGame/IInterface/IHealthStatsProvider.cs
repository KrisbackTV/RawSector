using System;
using UnityEngine;

public interface IHealthStatsProvider
{
    float CurrentHealth { get; }
    float MaxHealth { get; }
    float HealthRegenRate { get; }
    float HealthRegenDelay { get; }
    event Action<float, float> OnHealthChanged;

    bool isDead { get; }
    event Action OnDead;

    void UpdateHealth(float value);
}
