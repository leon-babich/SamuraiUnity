using UnityEngine;

public class SwordSlashView : MonoBehaviour
{
    [SerializeField] private Sword sword;

    Animator animator;
    const string Attack = "Attack";

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    private void Start() {
        sword.OnSwordSwing += Sword_OnSwordSwing;
    }

    private void Sword_OnSwordSwing(object sender, System.EventArgs e) {
        animator.SetTrigger(Attack);
    }
}
