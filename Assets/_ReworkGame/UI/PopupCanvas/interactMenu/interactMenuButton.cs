using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class interactMenuButton : MonoBehaviour
{
    [SerializeField] Button _button;
    [SerializeField] TextMeshProUGUI _nameButton;

    private ItemActionType _actionType;
    private Action<ItemActionType> _onClick;


    private void Awake()
    {
        if (_button == null)
            _button = GetComponent<Button>();

        if (_button != null)
            _button.onClick.AddListener(HandleClick);
    }


    public void InitializeButton(string nameButton, ItemActionType actionType, Action<ItemActionType> onClick)
    {
        _actionType = actionType;
        _onClick = onClick;

        if(_nameButton != null) 
            _nameButton.text = nameButton; 
    }


    private void HandleClick()
    {
        _onClick?.Invoke(_actionType);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(HandleClick);
    }
}
