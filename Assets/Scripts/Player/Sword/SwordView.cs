using UnityEngine;

public class SwordView : MonoBehaviour
{
    [SerializeField] private Sword sword;
    const string ATTACK = "Attack";

    readonly int AttackHash = Animator.StringToHash(name: ATTACK);

    Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    private void Start() {
        sword.OnSwordSwing += Sword_OnSwordSwing;
    }

    private void OnDestroy()
    {
        sword.OnSwordSwing -= Sword_OnSwordSwing;
    }

    private void Sword_OnSwordSwing(object sender, System.EventArgs e) {
        animator.SetTrigger(AttackHash);
    }

    public void TriggerEndAttackAnimation() {
        sword.AttackDisactivate();
    }
}
