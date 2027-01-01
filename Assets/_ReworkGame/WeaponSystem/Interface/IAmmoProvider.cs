public interface IAmmoProvider
{
    // Проверяет, есть ли патроны, и если да — забирает их
    int TryExtractAmmo(string ammoType, int amount);
}