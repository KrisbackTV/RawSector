using UnityEngine;

public interface IUIPanel
{
    bool  ClosesOnEscape { get; }
    void SetActive(bool value);
    void OnClosed();
}
