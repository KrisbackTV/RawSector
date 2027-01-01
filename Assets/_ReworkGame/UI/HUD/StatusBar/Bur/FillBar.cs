using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FillBar : MonoBehaviour
{
    [SerializeField] private Image _fillImage;
    [SerializeField] private TextMeshProUGUI _amountText;


    private void Awake()
    {
        if (_fillImage == null || _amountText == null)
            GameLog.LogWarning($"Отсутствует один из объектов fillImage: {_fillImage != null}, _amountText: {_amountText != null}");
    }

    public void UpdateBar(float value, float maxHp)
    {
        float ratio = maxHp > 0 ? Mathf.Clamp01(value / maxHp) : 0f;

        if (_fillImage != null)
            _fillImage.fillAmount = ratio;

        if (_amountText != null)
            _amountText.text = ($"{Mathf.RoundToInt(value)}%");
    }
}
