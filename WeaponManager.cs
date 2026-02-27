using UnityEngine;

/// <summary>
/// Central weapon controller that delegates firing to either hitscan or projectile systems
/// based on the currently equipped weapon configuration.
/// Supports primary and secondary fire modes, shotgun spread, burst fire, and rocket launchers.
/// </summary>
public class WeaponManager : MonoBehaviour
{
    [Header("Systems")]
    [SerializeField] private HitscanShooting hitscanShooting;
    [SerializeField] private ProjectileShooting projectileShooting;
    [SerializeField] private BulletCounter bulletMag;
    [SerializeField] private ParticleSystem muzzleFlash;

    [Header("Primary Fire")]
    [SerializeField] private int damage;
    [SerializeField] private float range;
    [SerializeField] private float cooldownDuration;
    [SerializeField] private int bulletPerShot;
    [SerializeField] private string bulletType;

    [Header("Secondary Fire")]
    [SerializeField] private int altDamage;
    [SerializeField] private float altRange;
    [SerializeField] private float altCooldownDuration;
    [SerializeField] private int altBulletPerShot;

    [Header("Weapon Mode")]
    [SerializeField] private bool isHitscanMode;
    [SerializeField] private bool isShotgunMode;
    [SerializeField] private bool isRocketLauncher;

    // Cooldown state
    private bool canShoot = true;
    private float cooldownTimer = 0f;

    private void Update()
    {
        HandleCooldown();

        if (Input.GetMouseButton(0) && canShoot)
        {
            HandlePrimaryFire();
        }
        else if (Input.GetMouseButton(1) && canShoot)
        {
            HandleSecondaryFire();
        }
    }

    private void HandleCooldown()
    {
        if (!canShoot)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                canShoot = true;
            }
        }
    }

    private void HandlePrimaryFire()
    {
        if (isShotgunMode && bulletMag.UseBullets(bulletPerShot, bulletType))
        {
            hitscanShooting.ShotgunShoot(damage, range);
        }
        else if (!isShotgunMode && bulletMag.UseBullets(bulletPerShot, bulletType))
        {
            if (isHitscanMode)
                hitscanShooting.Shoot(damage, range);
            else
                projectileShooting.Shoot();
        }

        muzzleFlash.Play();
        StartCooldown();
    }

    private void HandleSecondaryFire()
    {
        if (isRocketLauncher && bulletMag.UseBullets(altBulletPerShot, bulletType))
        {
            projectileShooting.ShootRocket();
        }
        else if (!isShotgunMode && !isRocketLauncher && bulletMag.UseBullets(altBulletPerShot, bulletType))
        {
            hitscanShooting.BurstFire();
        }

        muzzleFlash.Play();
        StartCooldown();
    }

    private void StartCooldown()
    {
        canShoot = false;
        cooldownTimer = cooldownDuration;
    }

    /// <summary>
    /// Loads primary fire stats from a WeaponBase data object.
    /// </summary>
    public void EquipPrimary(WeaponBase primary)
    {
        damage = primary.damage;
        range = primary.range;
        cooldownDuration = primary.cooldownDuration;
        bulletPerShot = primary.bulletPerShot;
        bulletType = primary.bulletType;
    }

    /// <summary>
    /// Loads secondary fire stats from a WeaponBase data object.
    /// </summary>
    public void EquipAlternative(WeaponBase alt)
    {
        altDamage = alt.damage;
        altRange = alt.range;
        altCooldownDuration = alt.cooldownDuration;
        altBulletPerShot = alt.bulletPerShot;
    }

    public void SetShotgunMode(bool isShotgun) => isShotgunMode = isShotgun;
    public void ChangeMuzzle(ParticleSystem muzzle) => muzzleFlash = muzzle;
}
