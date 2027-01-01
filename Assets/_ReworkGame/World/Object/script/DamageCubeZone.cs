using System.Collections.Generic;
using UnityEngine;

public class DamageCubeZone : MonoBehaviour
{
    [Header("Размеры куба")]
    [SerializeField] private Vector3 _size = new Vector3(4f, 3f, 4f);
    [SerializeField] private Vector3 _centerOffset = Vector3.zero;

    [Header("Урон")]
    [SerializeField] private float _damagePerSecond = 15f;
    [SerializeField] private DamageType _damageType = DamageType.Kinetic;
    [SerializeField] private float _tickInterval = 0.25f;

    [Header("Фильтры и визуал")]
    [SerializeField] private LayerMask _targetLayers = ~0;
    [SerializeField] private QueryTriggerInteraction _triggerInteraction = QueryTriggerInteraction.Ignore;
    [SerializeField] private Color _gizmoColor = new Color(1f, 0.2f, 0.2f, 0.35f);
    [SerializeField] private bool _logDamage = false;

    private readonly Collider[] _hits = new Collider[32];
    private readonly Dictionary<IDamagable, float> _timers = new();
    private readonly HashSet<IDamagable> _seenThisTick = new();

    private void OnValidate()
    {
        _size.x = Mathf.Max(0.05f, _size.x);
        _size.y = Mathf.Max(0.05f, _size.y);
        _size.z = Mathf.Max(0.05f, _size.z);
        _tickInterval = Mathf.Max(0.02f, _tickInterval);
    }

    private void FixedUpdate()
    {
        Vector3 worldCenter = transform.TransformPoint(_centerOffset);
        Vector3 halfExtents = Vector3.Scale(_size * 0.5f, AbsVector(transform.lossyScale));

        int count = Physics.OverlapBoxNonAlloc(
            worldCenter,
            halfExtents,
            _hits,
            transform.rotation,
            _targetLayers,
            _triggerInteraction
        );

        _seenThisTick.Clear();

        for (int i = 0; i < count; i++)
        {
            Collider col = _hits[i];
            if (col == null) continue;

            IDamagable target = col.GetComponent<IDamagable>() ?? col.GetComponentInParent<IDamagable>();
            if (target == null) continue;

            _seenThisTick.Add(target);

            if (!_timers.TryGetValue(target, out float timer))
                timer = 0f;

            timer += Time.fixedDeltaTime;

            if (timer >= _tickInterval)
            {
                float amount = _damagePerSecond * timer;
                timer = 0f;

                target.TakeDamage(new DamageInfo(amount, _damageType));

                if (_logDamage)
                    GameLog.LogDebug($"[DamageCubeZone] {amount:F1} урона по {col.name}");
            }

            _timers[target] = timer;
        }

        // Сбрасываем таймеры тех, кто вышел из куба
        if (_timers.Count > 0)
        {
            List<IDamagable> toRemove = null;
            foreach (var pair in _timers)
            {
                if (!_seenThisTick.Contains(pair.Key))
                {
                    toRemove ??= new List<IDamagable>();
                    toRemove.Add(pair.Key);
                }
            }

            if (toRemove != null)
            {
                for (int i = 0; i < toRemove.Count; i++)
                    _timers.Remove(toRemove[i]);
            }
        }
    }

    private static Vector3 AbsVector(Vector3 v) =>
        new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = _gizmoColor;
        Gizmos.DrawCube(_centerOffset, _size);

        Color wire = _gizmoColor;
        wire.a = 1f;
        Gizmos.color = wire;
        Gizmos.DrawWireCube(_centerOffset, _size);
    }
}