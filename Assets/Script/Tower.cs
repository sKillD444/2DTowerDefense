using UnityEngine;
public class Tower : MonoBehaviour
{
    public float range = 3.5f;
    public float fireRate = 1.5f;
    public int cost = 50;
    public Sprite towerIcon;
    public LayerMask enemyLayer;
    public GameObject projectilePrefab;
    public Transform firePoint;

    public bool isBuilt = false;

    private Transform target;
    private float fireCountdown = 0f;

    private void Start()
    {
        InvokeRepeating(nameof(UpdateTarget), 0f, 0.2f);
    }

    private void Update()
    {

        if (!isBuilt || target == null) return;

        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }

        fireCountdown -= Time.deltaTime;
    }

    private void UpdateTarget()
    {
        if (target != null && Vector2.Distance(transform.position, target.position) <= range) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);

        if (hits.Length > 0)
        {
            target = hits[0].transform;
        }
        else
        {
            target = null;
        }

    }

    private void Shoot()
    {
        if (projectilePrefab != null && firePoint != null)
        {
            GameObject projGO = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Projectile proj = projGO.GetComponent<Projectile>();
            if (proj != null) proj.Seek(target);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}