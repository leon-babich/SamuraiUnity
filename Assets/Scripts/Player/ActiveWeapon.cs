using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    public static ActiveWeapon Instance { get; private set; }

    [SerializeField] private Sword sword;

    private void Awake() {
        Instance = this;
    }

    private void Update() {
        followMousePosition();
    }

    public Sword getActiveWeapon() {
        return sword;
    }

    void followMousePosition() {
        if (!Player.Instance.IsAlive) return;

/*        Vector3 mousePos = GameInput.Instance.getMousePosition();
        Vector3 playerPos = Player.Instance.getPlayerScreenPosition();
        transform.rotation = (mousePos.x < playerPos.x) ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);*/

        transform.rotation = Player.Instance.IsGoLeft ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);
    }
}
