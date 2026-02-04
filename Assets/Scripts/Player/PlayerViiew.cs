using UnityEngine;

public class PlayerViiew : MonoBehaviour
{
    Animator animator;
    SpriteRenderer spriteRenderer;
    /*FlashBlink flashBlink;*/

    const string IS_RUNNING = "IsRunning";
    const string IS_DIE = "IsDie";

    static readonly int RunningHash = Animator.StringToHash(name: IS_RUNNING);
    static readonly int DieHash = Animator.StringToHash(name: IS_DIE);

    private void Awake() {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        /*flashBlink = GetComponent<FlashBlink>();*/
    }

    private void Start()
    {
        Player.Instance.OnDie += Instance_OnDie;
    }

    private void Instance_OnDie(object sender, System.EventArgs e)
    {
        animator.SetBool(DieHash, true);
        /*flashBlink.StopBlinking();*/
    }

    private void Update() {
        animator.SetBool(RunningHash, Player.Instance.IsRunning());
        adjustPlyaerFacingDirection();
    }

    void adjustPlyaerFacingDirection() {
        if (!Player.Instance.IsAlive) return;

/*        Vector3 mousePos = GameInput.Instance.getMousePosition();
        Vector3 playerPos = Player.Instance.getPlayerScreenPosition();
        spriteRenderer.flipX = (mousePos.x < playerPos.x) ? true : false;*/

        spriteRenderer.flipX = Player.Instance.IsGoLeft ? true : false;
    }
}
