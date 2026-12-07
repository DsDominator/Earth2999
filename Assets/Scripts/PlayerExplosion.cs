using UnityEngine;

public class PlayerExplosion : MonoBehaviour
{
    [SerializeField] private float damage = 25f;
    private bool isCritical;

    public void SetDamage(float explosionDamage, bool critical = false)
    {
        damage = explosionDamage;
        isCritical = critical;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponentInParent<Enemy>();
            if (enemy != null)
                enemy.TakeDamage(damage, isCritical);
        }
    }
    public void DestroyExplosion()
    {
        Destroy(gameObject);
    }
}
