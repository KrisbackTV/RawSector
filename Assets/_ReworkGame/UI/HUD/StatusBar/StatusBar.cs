using UnityEngine;

public class StatusBar : MonoBehaviour
{
    [SerializeField] private FillBar HealthBar;
    [SerializeField] private FillBar StaminaBar;
    [SerializeField] private InformationPlate _ammoForMagazine;
    [SerializeField] private InformationPlate _ammoName;
    [SerializeField] private InformationPlate _shootingType;
    [SerializeField] private InformationPlate _reservAmmoCount;



    public void HealthUpdate(float value, float maxHp)
    {
        HealthBar.UpdateBar(value, maxHp);
    }

    public void StaminaUpdate(float value, float maxStamina)
    {
        StaminaBar.UpdateBar(value, maxStamina);
    }

    public void UpdateGunInfo(ItemInstance item)
    {
        if (item == null || item.WeaponModule == null)
        {
            _ammoForMagazine.UpdateInfo(" ");
            _ammoName.UpdateInfo(" ");
            return;
        }

        GunStats gunStats = item.WeaponModule.gunStats;
        _ammoForMagazine.UpdateInfo(gunStats.maxAmmo > 0 ? $"{item.CurrentAmmo} / {gunStats.maxAmmo}" : " ");
        _ammoName.UpdateInfo(gunStats.compatibleAmmo != null ? gunStats.compatibleAmmo._itemName : " ");


        //shootingType ДОПИСАТЬ
    }

    public void UpdateReservAmmoCount(string value)
    {
        _reservAmmoCount.UpdateInfo(value);
    }
}
