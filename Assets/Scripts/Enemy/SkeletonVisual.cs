using UnityEngine;

public class SkeletonVisual : MonoBehaviour
{
    [SerializeField] EnemyAI enemyAI;
    [SerializeField] EnemyEntity enemyEntity;
    [SerializeField] GameObject enemyShadow;

    Animator animator;
    SpriteRenderer spriteRenderer;

    const string IS_RUNNING = "IsRunning";
    const string CHASING_SPEED_MULT = "ChasingSpeedMult";
    const string ATTACK = "Attack";
    const string TAKE_HIT = "TakeHit";
    const string IS_DIE = "IsDie";

    static readonly int RunningHash = Animator.StringToHash(name: IS_RUNNING);
    static readonly int DieHash = Animator.StringToHash(name: IS_DIE);    
    static readonly int ChasingSpeedMultHash = Animator.StringToHash(name: CHASING_SPEED_MULT);
    static readonly int AttackHash = Animator.StringToHash(name: ATTACK);
    static readonly int TackHitHash = Animator.StringToHash(name: TAKE_HIT);


    private void Awake() {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        enemyAI.OnEnemyAttack += EnemyAI_OnEnemyAttack;
        enemyEntity.OnTakeHit += EnemyEntity_OnTakeHit;
        enemyEntity.OnDeath += EnemyEntity_OnDeath;
    }

    private void OnDestroy()
    {
        enemyAI.OnEnemyAttack -= EnemyAI_OnEnemyAttack;
        enemyEntity.OnTakeHit -= EnemyEntity_OnTakeHit;
        enemyEntity.OnDeath -= EnemyEntity_OnDeath;
    }

    private void Update() {
        animator.SetBool(RunningHash, enemyAI.IsRunning);
        animator.SetFloat(ChasingSpeedMultHash, enemyAI.GetRoamingAnimatorSpeed());
    }

    private void EnemyAI_OnEnemyAttack(object sender, System.EventArgs e)
    {
        animator.SetTrigger(AttackHash);
    }

    private void EnemyEntity_OnTakeHit(object sender, System.EventArgs e)
    {
        animator.SetTrigger(TackHitHash);
    }

    private void EnemyEntity_OnDeath(object sender, System.EventArgs e)
    {
        animator.SetBool(DieHash, true);
        spriteRenderer.sortingOrder = -1;
        enemyShadow.SetActive(false);
    }

    public void TriggerAttackStart()
    {
        enemyEntity.AttackActivate();
    }

    public void TriggerAttackEnd()
    {
        enemyEntity.AttackDisactivate();
    }
}
