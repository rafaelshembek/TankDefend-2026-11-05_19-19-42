using UnityEngine;

public class EnemyShooting : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefabs;

    [Header("Shooting Settings")]
    [SerializeField] private float fireRate = 2f;

    private float nextFireTime;


    public void TryShoot()
    {
        if (Time.time < nextFireTime) return;

        GameObject projectile = Instantiate(projectilePrefabs, firePoint.position, firePoint.rotation);
        projectile.GetComponent<Projectile>().Owner = gameObject;
        nextFireTime = Time.time + fireRate;
    }
}
