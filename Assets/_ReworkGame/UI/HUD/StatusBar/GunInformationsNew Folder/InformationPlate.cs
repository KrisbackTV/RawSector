using TMPro;
using UnityEngine;

public class InformationPlate : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void Awake()
    {
        if (_text == null)
            GameLog.LogWarning($"Отсутствует компонент text: {_text != null}");
    }

    public void UpdateInfo(string textInfo)
    {
        if (_text != null)
            _text.text = textInfo;
    }
}
