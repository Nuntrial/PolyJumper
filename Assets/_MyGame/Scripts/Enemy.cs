using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField, Header("à⁄ìÆë¨ìx")]
    private float _moveSpeed = 2f;

    [SerializeField, Header("É_ÉÅÅ[ÉW")]
    private int _attackPower = 1;

    [SerializeField, Header("è∞îªíËãóó£")]
    private float _groundCheckDistance = 0.6f;

    [SerializeField, Header("ï«îªíËãóó£")]
    private float _wallCheckDistance = 0.2f;

    [SerializeField, Header("éÄñSÉAÉjÉÅçƒê∂éûä‘")]
    private float _deathAnimationTime = 0.5f;

    [SerializeField, Header("éÄñSéûägëÂî{ó¶")]
    private float _deathScaleMultiplier = 1.3f;

    private Vector3 _defaultScale;

    private Rigidbody2D _rigid;
    private Collider2D _collider;
    private Animator _anim;
    private Camera _camera;

    private float _direction = 1f;

    private float _halfWidth;
    private float _enemyHalfWidth;

    private bool _isDead = false;

    private EnemySpawner _spawner;

    void Start()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _anim = GetComponent<Animator>();

        _camera = Camera.main;
        _defaultScale = transform.localScale;

        _halfWidth = _camera.orthographicSize * Screen.width / Screen.height;
        _enemyHalfWidth = _collider.bounds.extents.x;
    }

    void FixedUpdate()
    {
        if (_isDead) return;

        _CheckGround();
        _CheckWall();
        _CheckCameraEdge();
        _Move();
    }

    private void _Move()
    {
        _rigid.velocity = new Vector2(_direction * _moveSpeed, _rigid.velocity.y);
    }

    private void _Flip()
    {
        _direction *= -1;

        if (_direction > 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else
        {
            transform.eulerAngles = Vector3.zero;
        }
    }

    private void _CheckGround()
    {
        int mask = LayerMask.GetMask("Floor");

        Vector2 origin = new Vector2(
            transform.position.x + (_direction * 0.4f),
            transform.position.y
        );

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            Vector2.down,
            _groundCheckDistance,
            mask
        );

        if (hit.collider == null)
        {
            _Flip();
        }
    }

    private void _CheckWall()
    {
        int mask = LayerMask.GetMask("Floor");

        Vector2 origin = new Vector2(
            transform.position.x,
            transform.position.y
        );

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            new Vector2(_direction, 0),
            _wallCheckDistance,
            mask
        );

        if (hit.collider != null)
        {
            _Flip();
        }
    }

    private void _CheckCameraEdge()
    {
        float limitLeft = -_halfWidth + _enemyHalfWidth;
        float limitRight = _halfWidth - _enemyHalfWidth;

        if (transform.position.x < limitLeft)
        {
            transform.position = new Vector3(limitLeft, transform.position.y, transform.position.z);
            _Flip();
        }

        if (transform.position.x > limitRight)
        {
            transform.position = new Vector3(limitRight, transform.position.y, transform.position.z);
            _Flip();
        }
    }

    public void PlayerDamage(Player player)
    {
        if (_isDead) return;

        player.Damage(_attackPower);
    }

    public void Die()
    {
        if (_isDead) return;

        _isDead = true;
        transform.localScale = _defaultScale * _deathScaleMultiplier;

        if (_collider != null)
        {
            _collider.enabled = false;
        }

        if (_rigid != null)
        {
            _rigid.velocity = Vector2.zero;
            _rigid.simulated = false;
        }

        if (_anim != null)
        {
            //_anim.SetBool("Walk", false);
            _anim.SetBool("HitEnemy", true);

            // Ç±ÇÃÉtÉåÅ[ÉÄÇ≈ëJà⁄ÇîΩâfÇ≥ÇπÇÈ
            _anim.Update(0f);
        }

        StartCoroutine(_DeathCoroutine());
    }

    private IEnumerator _DeathCoroutine()
    {
        yield return new WaitForSeconds(_deathAnimationTime);

        if (_spawner != null)
        {
            _spawner.NotifyEnemyDead(gameObject);
        }

        Destroy(gameObject);
    }

    public void SetSpawner(EnemySpawner spawner)
    {
        _spawner = spawner;
    }
}