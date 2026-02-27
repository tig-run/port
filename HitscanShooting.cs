using UnityEngine;

/// <summary>
/// Handles hitscan-based shooting including single shot, burst fire, and shotgun spread.
/// Uses raycasts to detect hits instantly, applies damage to enemies, and spawns bullet decals.
/// </summary>
public class HitscanShooting : MonoBehaviour
{
    [Header("Burst Settings")]
    [SerializeField] private float timeBetweenShots = 0.8f;
    [SerializeField] private int burstSize = 4;
    [SerializeField] private float burstInterval = 1f;

    [Header("Recoil")]
    [SerializeField] private float recoilForce = 1.5f;
    [SerializeField] private MouseMove camScript;

    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject decalPrefab;
    [SerializeField] private BulletCounter bulletMag;

    [Header("Shotgun")]
    [SerializeField] private int pelletCount = 10;
    [SerializeField] private float pelletSpreadAngle = 3f;

    /// <summary>
    /// Fires a single hitscan ray. Damages enemies and spawns decals on walls.
    /// </summary>
    public void Shoot(int damage, float range)
    {
        if (!Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, range))
            return;

        ApplyHit(hit, damage);
    }

    /// <summary>
    /// Fires multiple pellets with random spread. Used for shotgun-type weapons.
    /// </summary>
    public void ShotgunShoot(int damage, float range)
    {
        for (int i = 0; i < pelletCount; i++)
        {
            float randomX = Random.Range(-pelletSpreadAngle, pelletSpreadAngle);
            float randomY = Random.Range(-pelletSpreadAngle, pelletSpreadAngle);

            Quaternion spreadRotation = Quaternion.Euler(randomX, randomY, 0f);
            Vector3 pelletDirection = spreadRotation * playerCamera.transform.forward;

            if (Physics.Raycast(playerCamera.transform.position, pelletDirection, out RaycastHit hit, range))
            {
                ApplyHit(hit, damage);
            }
        }
    }

    /// <summary>
    /// Fires a burst of shots with recoil applied to each.
    /// </summary>
    public void BurstFire()
    {
        StartCoroutine(ShootBurst());
    }

    private void ApplyHit(RaycastHit hit, int damage)
    {
        EnemyHealth health = hit.transform.GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        if (hit.transform.CompareTag("Wall") && decalPrefab != null)
        {
            Instantiate(decalPrefab, hit.point, Quaternion.FromToRotation(Vector3.up, hit.normal));
        }
    }

    private System.Collections.IEnumerator ShootBurst()
    {
        for (int i = 0; i < burstSize; i++)
        {
            camScript.ApplyRecoil(recoilForce);
            Shoot(10, 100);
            yield return new WaitForSeconds(timeBetweenShots);
        }

        yield return new WaitForSeconds(burstInterval);
    }
}
