using System;
using System.Threading;
using UnityEngine;

public class ReloadingModule : MonoBehaviour, IWeaponModule, IReloadModule
{
    [SerializeField] private float _reloadTime = 2f;

    private ItemInstance _currentWeaponData;
    private WeaponFacts _facts;
    private IAmmoProvider _ammoProvider;
    private CancellationTokenSource _reloadCts;

    public void Initialize(IWeaponContext ctx)
    {
        if (ctx == null) return;

        _currentWeaponData = ctx._currentWeaponData;
        _facts = ctx._weaponFacts;
        _ammoProvider = ctx._ammoProvider;


        var weaponModule = _currentWeaponData?.WeaponModule;
        if (weaponModule != null)
        {
            _reloadTime = Mathf.Max(0.05f, weaponModule.gunStats.reloadTime);
        }
    }

    public void StartReload()
    {
        if (_facts == null || _currentWeaponData == null) return;

        var gunStats = _currentWeaponData.WeaponModule;
        if (gunStats == null) return;

        if (_facts.IsReloading || _currentWeaponData.CurrentAmmo >= gunStats.gunStats.maxAmmo)
            return;

        ReloadAsync();
    }

    public void CancelReload()
    {
        var cts = Interlocked.Exchange(ref _reloadCts, null);
        if (cts != null)
        {
            try
            {
                if (!cts.IsCancellationRequested)
                    cts.Cancel();
            }
            catch (ObjectDisposedException) { }

            try
            {
                cts.Dispose();
            }
            catch (ObjectDisposedException) { }
        }

        if (_facts != null)
            _facts.IsReloading = false;
    }

    private async void ReloadAsync()
    {
        CancelReload();
        _reloadCts = new CancellationTokenSource();
        var token = _reloadCts.Token;

        _facts.IsReloading = true;
        GameLog.LogInfo("Началась перезарядка...");

        try
        {
            await Awaitable.WaitForSecondsAsync(_reloadTime, token);

            if (this == null || _facts == null || _currentWeaponData == null)
                return;

            var gunStats = _currentWeaponData.WeaponModule;
            if (gunStats == null)
            {
                GameLog.LogWarning("ReloadingModule: отсутствует gunStats.");
                return;
            }

            int ammoNeeded = gunStats.gunStats.maxAmmo - _currentWeaponData.CurrentAmmo;
            if (ammoNeeded <= 0)
            {
                GameLog.LogInfo("Магазин уже полон.");
                return;
            }

            if (_ammoProvider == null)
            {
                GameLog.LogWarning("ReloadingModule: ammoProvider == null.");
                return;
            }

            var ammoData = gunStats.gunStats.compatibleAmmo;
            if (ammoData == null)
            {
                GameLog.LogWarning("ReloadingModule: не задан compatibleAmmo.");
                return;
            }

            int extracted = _ammoProvider.TryExtractAmmo(ammoData._id, ammoNeeded);
            GameLog.LogDebug($"просим у инвентаря патроны id:{ammoData._id}, получено:{extracted}");

            if (extracted > 0)
            {
                int newAmmo = _currentWeaponData.CurrentAmmo + extracted;
                ItemData loadedAmmo = _currentWeaponData.LoadedAmmoData ?? ammoData;
                _facts.SetLoadedAmmo(loadedAmmo, newAmmo);
                GameLog.LogInfo("Перезарядка завершена!");
            }
            else
            {
                GameLog.LogInfo("Патронов нет! Перезарядка не удалась.");
            }
        }
        catch (OperationCanceledException)
        {
            GameLog.LogDebug("Перезарядка отменена.");
        }
        finally
        {
            if (_facts != null)
                _facts.IsReloading = false;

            if (_reloadCts != null && _reloadCts.Token == token)
            {
                _reloadCts.Dispose();
                _reloadCts = null;
            }
        }
    }

    private void OnDisable() => CancelReload();
    private void OnDestroy() => CancelReload();
}
