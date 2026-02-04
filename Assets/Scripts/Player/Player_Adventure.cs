using UnityEngine;
using System.Collections;
using System;

public class Player_Adventure : MonoBehaviour
{
    public static Player_Adventure Instance { get; private set; }

    //=== internal scripts ===
    KnockBack _knockBackSc;
    Weapon _weapon;
    Player_Adventure_Visual _visual;

    //=== internal components ===
    Camera _camera;
    Rigidbody2D _rb;

    Vector2 _inputVector;

    float _movingSpeed;
    int _maxHealth = 100;

    float _minMovingSpeed = 0.1f;
    bool _isRunning = false;
    int _currentHealth;
    bool _canTakeDamage = true;
    bool _isAlive = true;
    bool _isGoLeft = false;

    const int InitialSpeed = 4;

    public event EventHandler<MyEventArgs> OnChangingPlayerHealth;


    public bool IsAlive {
        get {
            return _isAlive;
        }
        set {
            _isAlive = value;
        }
    }

    public bool IsGoLeft {
        get {
            return _isGoLeft;
        }
        private set {
            _isGoLeft = value;
        }
    }


    void Awake()
    {
        Instance = this;
        _rb = GetComponent<Rigidbody2D>();
        _knockBackSc = GetComponent<KnockBack>();
        _camera = Camera.main;

        Transform child1 = transform.Find("Player_Adv_Visual");
        _visual = child1.GetComponent<Player_Adventure_Visual>();

        Transform child2 = transform.Find("Weapon");
        _weapon = child2.GetComponent<Weapon>();
    }

    private void Start()
    {
        GameInput.Instance.OnPlayerAttack += Player_OnPlayerAttack;
        _visual.OnEndAttackAnimation += _visual_OnEndAttackAnimation;

        _currentHealth = _maxHealth;
        _movingSpeed = InitialSpeed;
    }

    private void _visual_OnEndAttackAnimation(object sender, EventArgs e)
    {
        _weapon.AttackDisactivate();
    }

    private void Update()
    {
        _inputVector = GameInput.Instance.getMovingVector();
    }

    void FixedUpdate()
    {
        if (_knockBackSc.IsKnockBack)
            return;

        _rb.MovePosition(_rb.position + _inputVector * (_movingSpeed * Time.fixedDeltaTime));

        _isRunning =
            (Mathf.Abs(_inputVector.x) > _minMovingSpeed || Mathf.Abs(_inputVector.y) > _minMovingSpeed)
            ? true : false;

        if (_inputVector.x < 0) {
            IsGoLeft = true;
        }
        else if (_inputVector.x > 0) {
            IsGoLeft = false;
        }
    }

    private void OnDestroy()
    {
        GameInput.Instance.OnPlayerAttack -= Player_OnPlayerAttack;
    }

    public bool IsRunning()
    {
        return _isRunning;
    }

    public Vector3 getPlayerScreenPosition()
    {
        Vector3 playerPos = _camera.WorldToScreenPoint(transform.position);

        return playerPos;
    }

    public void TakeDamage(Transform enemyTransform, int damage)
    {
        if (_canTakeDamage) {
            _visual.DamageAnimation();
            _currentHealth = Mathf.Max(0, _currentHealth -= damage);
            _knockBackSc.GetKnockedBack(enemyTransform);

            OnChangingPlayerHealth?.Invoke(this, new MyEventArgs(_maxHealth, _currentHealth));

            DetectDeath();
        }
    }

    public void Attack()
    {
        _weapon.AttackActivate();
        _visual.AttackAnimation();
        GetComponent<AudioSource>().Play();
    }

    bool DetectDeath()
    {
        if (_currentHealth == 0) {
            IsAlive = false;
            GameInput.Instance.DisablePlayerMoving();

            _visual.DieAnimation();

            return true;
        }

        return false;
    }

    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
        Attack();
    }
}

public class MyEventArgs : EventArgs
{
    public int CurrentHealth { get; }
    public int Health { get; }
    public MyEventArgs(int data1, int data2)
    {
        Health = data1;
        CurrentHealth = data2;
    }
}
