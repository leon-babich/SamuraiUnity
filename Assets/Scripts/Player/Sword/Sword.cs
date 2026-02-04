using UnityEngine;
using System;

public class Sword : MonoBehaviour
{
    [SerializeField] int damageAmount = 2;

    public event EventHandler OnSwordSwing;

    PolygonCollider2D polygonCollider;

    private void Awake() {
        polygonCollider = GetComponent<PolygonCollider2D>();
    }

    private void Start() {
        polygonCollider.enabled = false;
        AttackDisactivate();
    }

    public void Attack() {
        AttackActivate();

        if (OnSwordSwing != null) {
            OnSwordSwing.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.transform.TryGetComponent(out EnemyEntity enemyEntity)) {
            enemyEntity.TakeDamage(damageAmount);
        }
    }

/*    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity)) {
            enemyEntity.TakeDamage(damageAmount);
        }
    }*/

    void AttackActivate() {
        polygonCollider.enabled = true;
        polygonCollider.isTrigger = true;
    }

    public void AttackDisactivate() {
        polygonCollider.enabled = false;
        polygonCollider.isTrigger = false;
    }
}
