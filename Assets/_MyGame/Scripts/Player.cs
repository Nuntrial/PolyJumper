using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField, Header("移動速度")]
    private float _moveSpeed = 5f;

    [SerializeField, Header("ジャンプ速度")]
    private float _jumpSpeed = 8f;

    [SerializeField, Header("中ジャンプ倍率")]
    private float _middleJumpMultiplier = 1.5f;

    [SerializeField, Header("大ジャンプ倍率")]
    private float _highJumpMultiplier = 2.0f;

    [SerializeField, Header("溜め1段階(秒)")]
    private float _chargeLevel1 = 1.0f;

    [SerializeField, Header("溜め2段階(秒)")]
    private float _chargeLevel2 = 2.0f;

    [SerializeField, Header("コヨーテタイム")]
    private float _coyoteTime = 0.15f;

    [SerializeField, Header("体力")]
    private int _hp;

    [SerializeField, Header("無敵時間")]
    private float _damageTime;

    [SerializeField, Header("点滅時間")]
    private float _flashTime;

    [Header("効果音")]
    [SerializeField] private AudioClip _jumpSE;
    [SerializeField] private AudioClip _lv2jumpSE;
    [SerializeField] private AudioClip _lv3jumpSE;
    [SerializeField] private AudioClip _damageSE;
    [SerializeField] private AudioClip _hitenemySE;
    [SerializeField] private AudioClip _fleezeSE;

    private Vector2 _inputDirection;

    private Rigidbody2D _rigid;
    private SpriteRenderer _spriteRenderer;
    private Animator _anim;
    private Collider2D _collider;

    private Camera _camera;

    private float _halfWidth;
    private float _playerHalfWidth;

    private bool _bJump;
    private bool _isTouchWall;
    private bool _isCharging;
    private bool _isFreeze;

    private float _chargeTime;
    private float _coyoteTimer;

    void Start()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<Collider2D>();

        _camera = Camera.main;

        _halfWidth = _camera.orthographicSize * Screen.width / Screen.height;
        _playerHalfWidth = _spriteRenderer.bounds.extents.x;
    }

    void Update()
    {
        if (MainManager.Instance != null)
        {
            if (!MainManager.Instance.IsPlaying()) return;
        }

        if (_isFreeze) return;

        _Move();
        _LookMoveDirect();
        _UpdatePositionLimit();

        if (_isCharging)
        {
            _chargeTime += Time.deltaTime;
            _chargeTime = Mathf.Min(_chargeTime, _chargeLevel2);
        }

        if (_coyoteTimer > 0)
        {
            _coyoteTimer -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        _HitFloor();
        _HitWall();
    }

    private void _Move()
    {
        float moveX = _inputDirection.x * _moveSpeed;

        if (_isTouchWall)
        {
            moveX = 0;
        }

        _rigid.velocity = new Vector2(moveX, _rigid.velocity.y);

        _anim.SetBool("Walk", _inputDirection.x != 0);
    }

    private void _LookMoveDirect()
    {
        if (_inputDirection.x > 0)
        {
            transform.eulerAngles = Vector3.zero;
        }
        else if (_inputDirection.x < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    private void _HitFloor()
    {
        int layerMask = LayerMask.GetMask("Floor");

        Vector2 rayPos = new Vector2(
            _collider.bounds.center.x,
            _collider.bounds.min.y - 0.05f
        );

        Vector2 raySize = new Vector2(
            _collider.bounds.size.x * 0.9f,
            0.1f
        );

        RaycastHit2D hit = Physics2D.BoxCast(
            rayPos,
            raySize,
            0,
            Vector2.down,
            0,
            layerMask
        );

        if (hit.collider == null)
        {
            _bJump = true;
            _anim.SetBool("Jump", true);
            return;
        }

        _bJump = false;
        _anim.SetBool("Jump", false);
        _coyoteTimer = _coyoteTime;
    }

    private void _HitWall()
    {
        int layerMask = LayerMask.GetMask("Floor");

        Vector2 raySize = new Vector2(0.1f, _collider.bounds.size.y * 0.9f);

        Vector2 rayPosRight = new Vector2(
            _collider.bounds.max.x + 0.05f,
            _collider.bounds.center.y
        );

        Vector2 rayPosLeft = new Vector2(
            _collider.bounds.min.x - 0.05f,
            _collider.bounds.center.y
        );

        RaycastHit2D hitRight = Physics2D.BoxCast(rayPosRight, raySize, 0, Vector2.right, 0, layerMask);
        RaycastHit2D hitLeft = Physics2D.BoxCast(rayPosLeft, raySize, 0, Vector2.left, 0, layerMask);

        _isTouchWall = hitRight.collider != null || hitLeft.collider != null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            _HitEnemy(collision.gameObject);
        }
    }

    private void _HitEnemy(GameObject enemy)
    {
        if (enemy == null) return;

        float halfScaleY = transform.lossyScale.y / 2.0f;
        float enemyHalfScaleY = enemy.transform.lossyScale.y / 2.0f;

        if (transform.position.y - (halfScaleY - 0.1f) >= enemy.transform.position.y + (enemyHalfScaleY - 0.1f))
        {
            Enemy enemyScript = enemy.GetComponent<Enemy>();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySE(_hitenemySE);
            }

            if (enemyScript != null)
            {
                enemyScript.Die();
            }
            else
            {
                Destroy(enemy);
            }

            _rigid.velocity = new Vector2(_rigid.velocity.x, 0);
            _rigid.AddForce(Vector2.up * _jumpSpeed, ForceMode2D.Impulse);
        }
        else
        {
            gameObject.layer = LayerMask.NameToLayer("PlayerDamage");
            StartCoroutine(_Damage());

            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.PlayerDamage(this);
            }
        }
    }

    IEnumerator _Damage()
    {
        Color color = _spriteRenderer.color;

        for (int i = 0; i < _damageTime; i++)
        {
            yield return new WaitForSeconds(_flashTime);
            _spriteRenderer.color = new Color(color.r, color.g, color.b, 0);

            yield return new WaitForSeconds(_flashTime);
            _spriteRenderer.color = new Color(color.r, color.g, color.b, 1);
        }

        _spriteRenderer.color = color;
        gameObject.layer = LayerMask.NameToLayer("Default");
    }

    public IEnumerator FreezePlayer(float time)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySE(_fleezeSE);
        }

        _isFreeze = true;

        _isCharging = false;
        _chargeTime = 0;
        _inputDirection = Vector2.zero;

        Vector2 velocity = _rigid.velocity;

        _rigid.velocity = Vector2.zero;
        _rigid.gravityScale = 0;

        yield return new WaitForSeconds(time);

        _rigid.gravityScale = 1;
        _rigid.velocity = velocity;

        _isFreeze = false;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _inputDirection = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (_isFreeze) return;

        if (context.started && (_coyoteTimer > 0 || !_bJump))
        {
            _isCharging = true;
            _chargeTime = 0;
        }

        if (context.canceled && (_coyoteTimer > 0 || !_bJump))
        {
            _isCharging = false;

            float jumpPower = _jumpSpeed;
            AudioClip playClip = _jumpSE;

            if (_chargeTime >= _chargeLevel2)
            {
                playClip = _lv3jumpSE;
                jumpPower = _jumpSpeed * _highJumpMultiplier;
            }
            else if (_chargeTime >= _chargeLevel1)
            {
                playClip = _lv2jumpSE;
                jumpPower = _jumpSpeed * _middleJumpMultiplier;
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySE(playClip);
            }

            _rigid.velocity = new Vector2(_rigid.velocity.x, 0);
            _rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);

            _bJump = true;
            _anim.SetBool("Jump", true);
        }
    }

    public void Damage(int damage)
    {
        _hp = Mathf.Max(_hp - damage, 0);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySE(_damageSE);
        }

        if (_hp <= 0)
        {
            Destroy(gameObject);
        }
    }

    public int GetHP()
    {
        return _hp;
    }

    private void _UpdatePositionLimit()
    {
        float halfWidth = _camera.orthographicSize * _camera.aspect;

        float limitX = Mathf.Clamp(
            _rigid.position.x,
            -halfWidth + _playerHalfWidth,
            halfWidth - _playerHalfWidth
        );

        _rigid.position = new Vector2(limitX, _rigid.position.y);
    }
}