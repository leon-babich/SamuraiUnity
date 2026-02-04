using UnityEngine;

public class KnockBack : MonoBehaviour
{
    [SerializeField] float knockBackForce = 3f;
    [SerializeField] float knockBackMovingTimerMax = 0.3f;

    public bool IsKnockBack { get; private set; }

    float _knockBackMovingTimer;

    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        IsKnockBack = false;
    }

    private void Update()
    {
        _knockBackMovingTimer -= Time.deltaTime;

        if (_knockBackMovingTimer < 0) {
            StopKnockBackMoving();
        }
    }

    public void GetKnockedBack(Transform damageSource)
    {
        IsKnockBack = true;
        _knockBackMovingTimer = knockBackMovingTimerMax;
        Vector2 difference = (transform.position - damageSource.position).normalized * knockBackForce / rb.mass;
        rb.AddForce(difference, ForceMode2D.Impulse);
    }

    public void StopKnockBackMoving()
    {
        rb.linearVelocity = Vector2.zero;
        IsKnockBack = false;
    }
}
