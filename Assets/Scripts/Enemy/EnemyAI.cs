using UnityEngine;
using UnityEngine.AI;
using KnightAdventure.Utils;
using System;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] EnemyEntity enemyEntity;
    /*[SerializeField] GameObject target;*/

    [SerializeField] private State startingState;
    [SerializeField] private float roamingDistanceMax = 7f;
    [SerializeField] private float roamingDistanceMin = 3f;
    [SerializeField] private float roamingTimeMax = 2f;

    [SerializeField] bool isChasingEnemy = false;
    [SerializeField] float chasingDistance = 4f;
    [SerializeField] float chasingSpeedMult = 2f;
    float roamingSpeed;
    float chasingSpeed;

    [SerializeField] bool isAttackingEnemy = false;
    [SerializeField] float attackingDistance = 2f;
    [SerializeField] float attackRate = 2f;
    float nextAttackTime = 0f;

    float nextCheckDirectionTime = 0f;
    float checkDirectionDuretion = 0.1f;
    Vector3 lastPosition;

    NavMeshAgent navMeshAgent;
    State currentState;
    float roamingTime;
    Vector3 roamPosition;
    Vector3 startingPosition;

    bool isTargetLogic = false;

    public event EventHandler OnEnemyAttack;

    public bool IsRunning {
        get {
            if (navMeshAgent.velocity == Vector3.zero) {
                return false;
            }
            else {
                return true;
            }
        }
    }

    enum State {
        Idle,
        Roaming,
        Chasing,
        Attacking,
        Death,
        GoTarget
    }

    private void Awake() {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        currentState = startingState;
        roamingTime = roamingTimeMax;

        roamingSpeed = navMeshAgent.speed;
        chasingSpeed = roamingSpeed * chasingSpeedMult;
    }

    private void Start() {
        enemyEntity.OnDeath += EnemyEntity_OnDeath;

        //Additional
        if(isTargetLogic) {
            GameInput.Instance.OnPlayerAttack += Instance_OnMoveTarget;
        }
    }

    void Update() 
    {
        if (currentState == State.Death) return;

        StateHandler();
        MovementDirectionHandler();
    }

    private void OnDestroy()
    {
        enemyEntity.OnDeath -= EnemyEntity_OnDeath;
    }

    public float GetRoamingAnimatorSpeed()
    {
        return navMeshAgent.speed / roamingSpeed;
    }

    void StateHandler()
    {
        switch (currentState) {
            case State.Roaming:
                roamingTime -= Time.deltaTime;

                if (roamingTime <= 0) {
                    Roaming();
                    roamingTime = roamingTimeMax;
                }

                checkCurrentState();

                break;
            case State.Chasing:
                chasingTarget();
                checkCurrentState();

                break;
            case State.Attacking:
                attackingTarget();
                checkCurrentState();

                break;
            case State.Death:
                break;
            case State.GoTarget:
                float distance = Vector3.Distance(transform.position, roamPosition);

                if (distance < 0.05) {
                    currentState = State.Roaming;
                }

                break;
            default:
            case State.Idle:
                break;
        }
    }

    void Roaming() {
        startingPosition = transform.position;
        roamPosition = getRoamingPosition();
        changeFacingDirection(startingPosition, roamPosition);
        navMeshAgent.SetDestination(roamPosition);
    }

    Vector3 getRoamingPosition() {
        return startingPosition + Utils.GetRandomDir() * UnityEngine.Random.Range(roamingDistanceMin, roamingDistanceMax);
    }

    void MovementDirectionHandler() {
        if(Time.time > nextCheckDirectionTime) {
            if(IsRunning) {
                changeFacingDirection(lastPosition, transform.position);
            } else if(currentState == State.Attacking) {
                changeFacingDirection(transform.position, Player_Adventure.Instance.transform.position);
            }

            lastPosition = transform.position;
            nextCheckDirectionTime = Time.time + checkDirectionDuretion;
        }
    }

    void changeFacingDirection(Vector3 sourcePos, Vector3 targetPos) {
        if(sourcePos.x > targetPos.x) {
            transform.rotation = Quaternion.Euler(0, -180, 0);
        }
        else {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    void chasingTarget() {
        navMeshAgent.SetDestination(Player_Adventure.Instance.transform.position);
    }

    void attackingTarget() {
        if(Time.time > nextAttackTime) {
            OnEnemyAttack?.Invoke(this, EventArgs.Empty);

            nextAttackTime = Time.time + attackRate;
        }
    }

    void checkCurrentState() {
        float distance = Vector3.Distance(transform.position, Player_Adventure.Instance.transform.position);
        State newState = State.Roaming;

        if(isChasingEnemy) {
            if(distance <= chasingDistance) {
                newState = State.Chasing;
            }
        }

        if(isAttackingEnemy) {
            if(distance <= attackingDistance) {
                if (Player_Adventure.Instance.IsAlive) newState = State.Attacking;
                else newState = State.Roaming;
            }
        }

        if(newState != currentState) {
            if(newState == State.Chasing) {
                navMeshAgent.ResetPath();
                navMeshAgent.speed = chasingSpeed;
            } else if (newState == State.Roaming) {
                roamingTime = 0;
                navMeshAgent.speed = roamingSpeed;
            } else if(newState == State.Attacking) {
                navMeshAgent.ResetPath();
            }

            currentState = newState;
        }
    }

    private void EnemyEntity_OnDeath(object sender, EventArgs e)
    {
        navMeshAgent.ResetPath();
        currentState = State.Death;
    }

    //Additional
    private void Instance_OnMoveTarget(object sender, System.EventArgs e)
    {
        if (currentState == State.GoTarget) {
            return;
        }

        currentState = State.GoTarget;
        setAgentPosition();
    }
  
    void setAgentPosition() {
        roamPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        roamPosition.z = 0;
        navMeshAgent.SetDestination(roamPosition);
    }
}
