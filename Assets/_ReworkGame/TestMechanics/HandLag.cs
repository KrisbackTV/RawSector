using UnityEngine;

public class PlayerHands : MonoBehaviour, IEntityModule
{
    [Header("References")]
    [Tooltip("Объект рук (WeaponHolder), который нужно двигать")]
    [SerializeField] private Transform _handsHolder;

    [Header("Sway Settings (Отставание от мыши)")]
    [Tooltip("Насколько далеко руки могут отставать. Больше = сильнее отставание.")]
    [SerializeField] private float _swayAmount = 0.03f;

    [Tooltip("Скорость, с которой руки возвращаются в центр.")]
    [SerializeField] private float _swaySmooth = 6f;

    [Tooltip("Максимальное смещение рук в сторону.")]
    [SerializeField] private float _maxSway = 0.05f;

    [Header("Jump Settings (Прыжки)")]
    [SerializeField] private float _jumpFallMultiplier = 0.05f;

    private IInputProvider _input;
    private CharacterController _characterController;

    private Vector3 _initialLocalPos;

    // Переменные для сглаживания (инерции)
    private float _currentMouseX;
    private float _currentMouseY;

    public void OnEntityInitializer(IEntityContext ctx)
    {
        _input = ctx.InputProvider;
        _characterController = ctx._characterController;

        if (_handsHolder != null)
        {
            _initialLocalPos = _handsHolder.localPosition;
        }
        else
        {
            GameLog.LogError("PlayerHands: Не передан Hands Holder!");
        }
    }

    private void Update()
    {
        if (_input == null || _handsHolder == null) return;

        // 1. Получаем ввод мыши
        Vector2 lookInput = _input.GetLook;

        // 2. Сглаживаем ввод (создаем "задержку")
        // Чем меньше _swaySmooth, тем более "вязкими" будут руки
        _currentMouseX = Mathf.Lerp(_currentMouseX, lookInput.x, Time.deltaTime * _swaySmooth);
        _currentMouseY = Mathf.Lerp(_currentMouseY, lookInput.y, Time.deltaTime * _swaySmooth);

        // 3. Считаем смещение
        // Если мышь идет вправо (положительный X), руки должны сдвинуться ВЛЕВО (минус X)
        float offsetX = Mathf.Clamp(-_currentMouseX * _swayAmount, -_maxSway, _maxSway);

        // Если мышь идет вверх, руки должны сдвинуться ВНИЗ
        float offsetY = Mathf.Clamp(-_currentMouseY * _swayAmount, -_maxSway, _maxSway);

        // 4. Инерция от прыжков/падений
        float fallOffset = 0f;
        if (_characterController != null)
        {
            // При падении (velocity.y < 0) руки идут вверх
            fallOffset = Mathf.Clamp(-_characterController.velocity.y * _jumpFallMultiplier, -0.1f, 0.1f);
        }

        // 5. Итоговая целевая позиция
        Vector3 targetPos = new Vector3(
            _initialLocalPos.x + offsetX,
            _initialLocalPos.y + offsetY + fallOffset,
            _initialLocalPos.z
        );

        // 6. Применяем позицию (но НЕ трогаем поворот!)
        _handsHolder.localPosition = Vector3.Lerp(_handsHolder.localPosition, targetPos, Time.deltaTime * 15f);
    }
}