using UnityEngine;
using System;

public class EnemyEntity : MonoBehaviour
{
    [SerializeField] EnemySO enemySO;
    [SerializeField] EnemyWeapon enemyWeaponScr;

    CapsuleCollider2D capsuleCollider;
    BoxCollider2D boxCollider;

    int _currentHealth;

    public event EventHandler OnTakeHit;
    public event EventHandler OnDeath;

    private void Awake() {
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Start() {
        _currentHealth = enemySO.enemyHealth;

        enemyWeaponScr.DamageAmount = enemySO.enemyDamageAmount;
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;

        OnTakeHit?.Invoke(this, EventArgs.Empty);

        detectDeath();
    }

    public void AttackActivate()
    {
        enemyWeaponScr.AttackActivate();
    }

    public void AttackDisactivate()
    {
        enemyWeaponScr.AttackDisactivate();
    }

    private void detectDeath() {
        if(_currentHealth <= 0) {
            AttackDisactivate();
            capsuleCollider.enabled = false;
            boxCollider.enabled = false;

            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
}
