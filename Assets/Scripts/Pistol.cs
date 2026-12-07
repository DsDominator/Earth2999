using UnityEngine;

public class Pistol : Weapon
{
    private bool explosiveRounds;

    protected override void Fire()
    {
        if (firePos == null || bulletPrefabs == null)
            return;

        GameObject bulletObject = Instantiate(
            bulletPrefabs,
            firePos.position,
            firePos.rotation
        );

        if (explosiveRounds)
        {
            PlayerBullet bullet = bulletObject.GetComponent<PlayerBullet>();
            if (bullet != null)
                bullet.EnableExplosion();
        }
    }
    public override void ApplyUpgrade(UpgradeType upgrade)
    {
        switch (upgrade)
        {
            case UpgradeType.PistolFireRate:
                shotDelay *= 0.85f;
                break;

            case UpgradeType.PistolAmmoCapacity:
                maxAmmo = Mathf.CeilToInt(maxAmmo * 1.2f);
                currentAmmo = maxAmmo;
                break;

            case UpgradeType.PistolReloadSpeed:
                reloadTime *= 0.8f;
                break;

            case UpgradeType.PistolExplosiveRounds:
                explosiveRounds = true;
                maxAmmo = Mathf.Max(1, Mathf.FloorToInt(maxAmmo * 0.75f));
                currentAmmo = Mathf.Min(currentAmmo, maxAmmo);
                UpdateAmmoText();
                break;
        }
    }
}
