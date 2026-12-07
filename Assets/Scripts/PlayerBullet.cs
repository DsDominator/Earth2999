
using UnityEngine;
using System.Collections.Generic;

public class PlayerBullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float timeDestroy = 2f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private GameObject bloodPrefabs;

    private float finalDamage;
    private bool isCritical;

    [Header("Penetration")]
    [SerializeField] private int maxPenetration = 1;
    [Header("Explosive Rounds")]
    [SerializeField] private float explosionRadius = 2.5f;
    [SerializeField] private GameObject explosionPrefab;
    private bool explodesOnHit;

    private int enemiesHit = 0;

    // Theo dõi Enemy đã trúng đạn
    private HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    // Theo dõi Turret đã trúng đạn
    private HashSet<Turret> hitTurrets = new HashSet<Turret>();

    void Start()
    {
        PlayerStats stats = FindAnyObjectByType<PlayerStats>();

        float damageMultiplier = stats != null
            ? stats.damageMultiplier
            : 1f;

        finalDamage = damage * damageMultiplier;

        isCritical = stats != null && Random.value < stats.critChance;
        if (isCritical)
        {
            finalDamage *= stats.critDamageMultiplier;
        }
        Destroy(gameObject, timeDestroy);
    }

    void Update()
    {
        MoveBullet();
    }

    void MoveBullet()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // =========================
        // HIT ENEMY
        // =========================

        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponentInParent<Enemy>();

            if (enemy == null || hitEnemies.Contains(enemy))
                return;

            hitEnemies.Add(enemy);

            enemy.TakeDamage(finalDamage, isCritical);

            if (bloodPrefabs != null)
            {
                GameObject blood = Instantiate(
                    bloodPrefabs,
                    transform.position,
                    Quaternion.identity
                );

                Destroy(blood, 1f);
            }

            enemiesHit++;
        }

        // =========================
        // HIT TURRET
        // =========================

        else if (collision.CompareTag("Turret"))
        {
            Turret turret = collision.GetComponentInParent<Turret>();

            if (turret == null || hitTurrets.Contains(turret))
                return;

            hitTurrets.Add(turret);

            turret.TakeDamage(finalDamage);

            enemiesHit++;
        }
        else
        {
            return;
        }

        // =========================
        // PENETRATION
        // =========================

        if (enemiesHit >= maxPenetration)
        {
            if (explodesOnHit)
                Explode();

            Destroy(gameObject);
        }
    }

    public void EnableExplosion()
    {
        explodesOnHit = true;
    }

    private void Explode()
    {
        float explosionDamage = finalDamage * 0.5f;

        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );

            PlayerExplosion playerExplosion =
                explosion.GetComponentInChildren<PlayerExplosion>();

            if (playerExplosion != null)
            {
                playerExplosion.SetDamage(explosionDamage, isCritical);
                return;
            }
        }

        // Fallback for prefabs without a PlayerExplosion component.
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        HashSet<Enemy> damagedEnemies = new HashSet<Enemy>();
        HashSet<Turret> damagedTurrets = new HashSet<Turret>();

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Enemy enemy = hit.GetComponentInParent<Enemy>();
                if (enemy != null && damagedEnemies.Add(enemy))
                    enemy.TakeDamage(explosionDamage, isCritical);
            }
            else if (hit.CompareTag("Turret"))
            {
                Turret turret = hit.GetComponentInParent<Turret>();
                if (turret != null && damagedTurrets.Add(turret))
                    turret.TakeDamage(explosionDamage);
            }
        }
    }

    public void UpgradePenetration(int amount)
    {
        maxPenetration += amount;
    }
}
