using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class PopupController : MonoBehaviour
{
    //canvas
    [SerializeField] private CanvasGroup _group;
    [SerializeField] private Button _backdropButton;
    [SerializeField] private RectTransform _popupContainer;

    private readonly List<GameObject> _openPopups = new();

    public int _openCount => _openPopups.Count;
    public bool HasOpenPopups => _openPopups.Count > 0;


    public void Initialize()
    {
        Subscribe();
        SetVisible();
    }

    public GameObject OpenPopup(GameObject prefab, Vector2 screenPosition, float pad = 8)
    {
        if (prefab == null || _popupContainer == null) return null;

        GameObject popup = Instantiate(prefab, _popupContainer);
        _openPopups.Add(popup);

        if (popup.TryGetComponent(out RectTransform popupRect))
        {
            ApplyScreenPosition(popupRect, screenPosition, pad);
        }

        SetVisible();
        return popup;
    }


    public void ClosePopup()
    {
        if (_openCount == 0) return;

        int lastMenu = _openPopups.Count - 1;
        GameObject topPopup = _openPopups[lastMenu];
        _openPopups.RemoveAt(lastMenu);

        if (topPopup != null) 
            Destroy(topPopup);

        SetVisible();
    }


    public void CloseAllPopups()
    {
        if (_openCount == 0) return;

        for (int i = _openPopups.Count - 1; i >= 0; i--)
        {
            GameObject popup = _openPopups[i];
            _openPopups.RemoveAt(i);

            if (popup != null)
                Destroy(popup);
        }

        SetVisible();
    }

    //public void OpenInteractMenu(Vector2 position, ItemInstance item)
    //{
    //    var prefabMenu = CoreScene.Instance._assetsLibrarySO.UIInteractMenuPrefab;
    //    if (prefabMenu == null) return;

    //    var menu = Instantiate(prefabMenu, _popupContainer);
    //    _openPopups.Add(menu);

    //    if (menu.TryGetComponent(out InteractMenuManager controller))
    //    {
    //        if (item.Data._actions.Count > 0)
    //        {
    //            controller.Initialize(item);
    //        }
    //    }

    //    if (menu.TryGetComponent(out RectTransform menuRect))
    //    {
    //        ApplyScreenPosition(menuRect, position);
    //    }

    //    SetVisible();
    //}

    private void ApplyScreenPosition(RectTransform menuRect, Vector2 screenPosition, float pad)
    {
        Canvas canvas = _popupContainer.GetComponentInParent<Canvas>();
        Camera cam = (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? null
            : canvas?.worldCamera;

        // Переводим экранные координаты (мышь/слот) в локальные координаты _popupContainer
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _popupContainer,
            screenPosition,
            cam,
            out Vector2 localPoint
        );

        menuRect.localScale = Vector3.one;
        menuRect.anchoredPosition = localPoint;

        // Пересчитываем размер (важно для Content Size Fitter)
        Canvas.ForceUpdateCanvases();

        // Подтягиваем углы обратно в экран, если меню вылезло за край
        Vector3[] corners = new Vector3[4];
        menuRect.GetWorldCorners(corners);

        float dx = 0f;
        float dy = 0f;

        if (corners[2].x > Screen.width - pad) dx = (Screen.width - pad) - corners[2].x;
        if (corners[0].x + dx < pad) dx = pad - corners[0].x;

        if (corners[2].y > Screen.height - pad) dy = (Screen.height - pad) - corners[2].y;
        if (corners[0].y + dy < pad) dy = pad - corners[0].y;

        menuRect.position += new Vector3(dx, dy, 0f);
    }


    //canvas

    public void SetVisible() => SetVisible(HasOpenPopups);

    public void SetVisible(bool visible)
    {
        if (_group == null) return;

        _group.alpha = visible ? 1f : 0f;
        _group.interactable = visible;
        _group.blocksRaycasts = visible;
    }



    private void Subscribe()
    {
        if(_backdropButton != null)
            _backdropButton.onClick.AddListener(ClosePopup);
    }

    private void UnSubscribe()
    {
        if (_backdropButton != null)
            _backdropButton.onClick.RemoveListener(ClosePopup);
    }



    private void OnDestroy()
    {
        UnSubscribe();
    }
}
