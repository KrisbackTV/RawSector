using UnityEngine;

public interface IFireModule : IWeaponModule
{
    void OnTriggerInput();

    void OnTriggerReleased();
}

public interface IReloadModule : IWeaponModule
{
    void StartReload();
}
