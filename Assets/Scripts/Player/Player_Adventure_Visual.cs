using UnityEngine;
using System;

public class Player_Adventure_Visual : MonoBehaviour
{
    Animator animator;
    SpriteRenderer spriteRenderer;

    public event EventHandler OnEndAttackAnimation;


    const string IS_RUNNING = "IsRunning";
    const string IS_DIE = "IsDie";
    const string ATTACK = "Attacking";
    const string DAMAGE = "Damage";

    static readonly int RunningHash = Animator.StringToHash(name: IS_RUNNING);
    static readonly int DieHash = Animator.StringToHash(name: IS_DIE);
    static readonly int AttackHash = Animator.StringToHash(name: ATTACK);
    static readonly int DamageHash = Animator.StringToHash(name: DAMAGE);

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TriggerEndAttack()
    {
        OnEndAttackAnimation?.Invoke(this, EventArgs.Empty);
    }

    public void AttackAnimation()
    {
        animator.SetTrigger(AttackHash);
    }

    public void DamageAnimation()
    {
        animator.SetTrigger(DamageHash);
    }

    public void DieAnimation()
    {
        animator.SetBool(DieHash, true);
    }

    private void Update()
    {
        animator.SetBool(RunningHash, Player_Adventure.Instance.IsRunning());

        adjustPlyaerFacingDirection();
    }

    void adjustPlyaerFacingDirection()
    {
        if (!Player_Adventure.Instance.IsAlive) return;

        spriteRenderer.flipX = Player_Adventure.Instance.IsGoLeft ? true : false;
    }
}
