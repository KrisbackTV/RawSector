using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public struct StanceStats
{
    public float _standHeight;
    public float _crouchHeight;
    public float _proneHeight;
}

[Serializable]
public struct MovementStats
{
    public float _sprintSpeed;
    public float _standSpeed;
    public float _crouchSpeed;
    public float _proneSpeed;
    public float _jumpForce;
}

[Serializable]
public struct HealthStats
{
    public float _maxHealth;
    public float _healthRegenRate;
    public float _healthRegenDelay;
}

[Serializable]
public struct StaminaStats
{
    public float _maxStamina;
    public float _staminaRegenRate;
    public float _staminaRegenDelay;
    public float _sprintCost;
    public float _jumpCost;
}


public enum WeaponType
{
    Pistol, //Пистолет
    Rifle, //Атомат
    Shotgun, //Дробовик
    Sniper, //Снайперка
    SMG //Пистолет-Пулемет
}

[Serializable]
public struct GunStats
{
    [Tooltip("")]
    public WeaponType weaponType;


    [Tooltip("Варианты стрельбы")]
    public List<FireMode> availableModes;


    [Tooltip("кол-во выстрелов за раз стрельбы очередями")]
    public int burstCount; //за один выстрел (базвоое значение: 3)
    [Tooltip("Задержка между выстрелами")]
    public float _burstDelay; //задержка между выстрелами


    [Tooltip("Разброс")] 
    public float spreadAngle; // разброс
    [Tooltip("Урон")]
    public float damage;
    [Tooltip("Скорострельность")]
    public float roundsPerMinute;
    [Tooltip("Дистанция стрельбы")]
    public float range;
    [Tooltip("Мак. патронов")]
    public int maxAmmo;
    [Tooltip("скорость перезарядки")]
    public float reloadTime;
    [Tooltip("Подходящий патрон")]
    public ItemData compatibleAmmo;
}


public enum AmmoType
{
    [InspectorName("Обычный")]
    Base,
    [InspectorName("Бронебойный")]
    ArmorPiercing,
    [InspectorName("Экспансивный")]
    Expansive,
    [InspectorName("")]
    Incendiary,
    [InspectorName("Пуля")]
    Slug, // только для 12mm
}
public enum AmmoCaliber
{
    [InspectorName("9mm")]
    Cal_9mm,
    [InspectorName("12mm")]
    Cal_12mm,
    [InspectorName("5.45mm")]
    Cal_545mm,
    [InspectorName("5.56mm")]
    Cal_556mm,
    [InspectorName("7.62mm")]
    Cal_762mm
}


[Serializable]
public struct AmmoStats
{
    [Tooltip("Тип патрона")]
    public AmmoType ammoType;

    [Tooltip("Калибр патрона")]
    public AmmoCaliber ammoCaliber;

    [Tooltip("Кол-во точек за выстрел")]
    public int pelletsCount;

    [Tooltip("Доп. урон")]
    public float addDamage;

    [Tooltip("Пробитие")]
    public float armorPenetration;

    [Tooltip("Шанс кровотека")]
    public float bleedChance;
}

public enum DamageType
{
    [InspectorName("Пули, взрывы")]
    Kinetic,    // Пули, взрывы
    [InspectorName("Мутанты")]
    Bite,       // Мутанты (собаки, кровососы)
    [InspectorName("Радиационные очаги")]
    Radiation,  // Радиационные очаги
    [InspectorName("Электра, Жарка, Карусель")]
    Anomaly,    // Электра, Жарка, Карусель
    [InspectorName("Урон от кровотечения")]
    Bleeding    // Урон от кровотечения
}

public enum HitZone
{
    [InspectorName("Конечность")]
    Legs,
    [InspectorName("Туловище")]
    Torso,
    [InspectorName("Голова")]
    Head,
}

public struct DamageInfo
{
    [Tooltip("Урон")]
    public float RawAmount;
    [Tooltip("Тип урона")]
    public DamageType Type;
    [Tooltip("Место попадения")]
    public HitZone Zone;
    [Tooltip("Имя сущности")]
    public string SourceName;

    public DamageInfo(float amount, DamageType type, string sourceName = "Неизвестно", HitZone zone = HitZone.Legs)
    {
        RawAmount = amount;
        Type = type;
        SourceName = sourceName;
        Zone = zone;
    }
}

public enum FireMode
{
    Single, // Одиночный
    Burst,  // Очередь по 3
    Auto    // Автоматический
}


public class GameStruct
{
    
}
