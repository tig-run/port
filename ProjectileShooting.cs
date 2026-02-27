using UnityEngine;

/// <summary>
/// Handles physics-based projectile shooting for standard and rocket projectiles.
/// Projectiles are instantiated at the weapon's spawn point and launched with configurable force.
/// </summary>
public class ProjectileShooting : MonoBehaviour
{
    [Header("Projectile Prefabs")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject rocketPrefab;

    [Header("References")]
    [SerializeField] private WeaponSwitch weaponSwitch;
    [SerializeField] private BulletCounter bulletMag;

    [Header("Settings")]
    [SerializeField] private float shootForce = 100f;
    [SerializeField] private float splashRadius = 5f;

    /// <summary>
    /// Fires a standard projectile from the weapon's spawn point.
    /// </summary>
    public void Shoot()
    {
        LaunchProjectile(projectilePrefab);
    }

    /// <summary>
    /// Fires a rocket projectile with splash damage potential.
    /// </summary>
    public void ShootRocket()
    {
        LaunchProjectile(rocketPrefab);
    }

    private void LaunchProjectile(GameObject prefab)
    {
        if (prefab == null || weaponSwitch == null) return;

        GameObject projectile = Instantiate(prefab, weaponSwitch.bulletSpawn.position, weaponSwitch.bulletSpawn.rotation);
        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(weaponSwitch.bulletSpawn.forward * shootForce, ForceMode.VelocityChange);
        }
    }
}
