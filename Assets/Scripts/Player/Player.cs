using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    KnockBack _knockBackSc;

    Rigidbody2D _rb;
    Vector2 _inputVector;

    [SerializeField] float _movingSpeed;
    [SerializeField] int _maxHealth;
    [Space(10)]
    [SerializeField] int _dashMultiple;
    [SerializeField] TrailRenderer dashTrail;
    [SerializeField] float _dashCoolDownTime = 0.5f;

    public event EventHandler OnDie;
    public event EventHandler OnFlashBlink;

    float _minMovingSpeed = 0.1f;
    bool _isRunning = false;
    int _currentHealth;
    bool _canTakeDamage = true;
    bool _isAlive = true;
    bool _isGoLeft = false;
    float _dashTime = 0.2f;
    bool _isDashEnable = true;

    const int InitialSpeed = 4;

    Camera _camera;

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


    void Awake() {
        Instance = this;
        _rb = GetComponent<Rigidbody2D>();
        _knockBackSc = GetComponent<KnockBack>();
        _camera = Camera.main;
    }

    private void Start() {
        GameInput.Instance.OnPlayerAttack += Player_OnPlayerAttack;
        GameInput.Instance.OnPlayerDash += Instance_OnPlayerDash;

        _currentHealth = _maxHealth;
        _movingSpeed = InitialSpeed;
    }

    private void Update() {
        _inputVector = GameInput.Instance.getMovingVector();
    }

    void FixedUpdate() {
        if(_knockBackSc.IsKnockBack) 
            return;

        _rb.MovePosition(_rb.position + _inputVector * (_movingSpeed * Time.fixedDeltaTime));

        _isRunning = 
            (Mathf.Abs(_inputVector.x) > _minMovingSpeed || Mathf.Abs(_inputVector.y) > _minMovingSpeed) 
            ? true : false;

        if (_inputVector.x < 0) {
            IsGoLeft = true;
        }
        else if(_inputVector.x > 0) {
            IsGoLeft = false;
        }
    }

    private void OnDestroy()
    {
        GameInput.Instance.OnPlayerAttack -= Player_OnPlayerAttack;
    }

    public bool IsRunning() {
        return _isRunning;
    }

    public Vector3 getPlayerScreenPosition() {
        Vector3 playerPos = _camera.WorldToScreenPoint(transform.position);

        return playerPos;
    }

    public void TakeDamage(Transform enemyTransform, int damage)
    {
        if(_canTakeDamage) {
            _currentHealth = Mathf.Max(0, _currentHealth -= damage);
            _knockBackSc.GetKnockedBack(enemyTransform);

            OnFlashBlink?.Invoke(this, EventArgs.Empty);

            DetectDeath();
        }
    }

    bool DetectDeath()
    {
        if (_currentHealth == 0) {
            IsAlive = false;
            GameInput.Instance.DisablePlayerMoving();

            OnDie?.Invoke(this, EventArgs.Empty);

            return true;
        }

        return false;
    }

    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
        ActiveWeapon.Instance.getActiveWeapon().Attack();
    }

    private void Instance_OnPlayerDash(object sender, EventArgs e)
    {
        if(_isDashEnable)
            dash();
    }

    void dash()
    {
        _movingSpeed *= _dashMultiple;
        dashTrail.emitting = true;
        _isDashEnable = false;

        StartCoroutine(DashRoutine());
    }

    IEnumerator DashRoutine()
    {
        yield return new WaitForSeconds(_dashTime);

        _movingSpeed = InitialSpeed;
        dashTrail.emitting = false;

        yield return new WaitForSeconds(_dashCoolDownTime);
        _isDashEnable = true;
    }
}
