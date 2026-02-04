using UnityEngine;
using System.Collections;

public class EnemyWeapon : MonoBehaviour
{
    PolygonCollider2D polygonCollider;

    int damageAmount;
    bool is_Attack_CoolDown;
    float attack_CoolDown_time = 0.3f;

    public int DamageAmount {
        get {
            return damageAmount;
        }
        set {
            damageAmount = value;
        }
    }

    private void Awake()
    {
        polygonCollider = GetComponent<PolygonCollider2D>();
    }

    private void Start()
    {
        AttackDisactivate();
        is_Attack_CoolDown = false;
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player_Adventure player) && is_Attack_CoolDown == false) {
            player.TakeDamage(transform, damageAmount);

            is_Attack_CoolDown = true;
            StartCoroutine(CoolDown());
        }
    }

    IEnumerator CoolDown()
    {
        yield return new WaitForSeconds(attack_CoolDown_time);

        is_Attack_CoolDown = false; 
    }

    /*    private void OnTriggerStay2D(Collider2D collision)
        {
            if (collision.transform.TryGetComponent(out Player_Adventure player)) {
                player.TakeDamage(transform, damageAmount);
            }
        }*/
}
