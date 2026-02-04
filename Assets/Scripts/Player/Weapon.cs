using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] int damageAmount = 2;

    PolygonCollider2D polygonCollider;

    private void Awake()
    {
        polygonCollider = GetComponent<PolygonCollider2D>();
    }

    private void Start()
    {
        polygonCollider.enabled = false;
        AttackDisactivate();
    }

    public void Attack()
    {
        AttackActivate();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity)) {
            enemyEntity.TakeDamage(damageAmount);
        }
    }


    public void AttackActivate()
    {
        polygonCollider.enabled = true;
        polygonCollider.isTrigger = true;
    }

    public void AttackDisactivate()
    {
        polygonCollider.enabled = false;
        polygonCollider.isTrigger = false;
    }
}
