using System.Collections;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("シェイク")]
    [SerializeField] private float _shakeTime = 0.3f;
    [SerializeField] private float _shakeMagnitude = 0.2f;

    [Header("高所落下設定")]
    [SerializeField] private float _fallHeight = 80f; // 高所判定高さ
    [SerializeField] private float _freezeTime = 1f;
    [SerializeField] private float _recoverSpeed = 3f;

    [Header("カメラ先読み")]
    [SerializeField] private float _lookAheadUp = 1.5f;
    [SerializeField] private float _lookAheadDown = 3.0f;

    [Header("追従速度")]
    [SerializeField] private float _followSpeed = 6f;

    private Player _player;
    private Rigidbody2D _playerRigid;

    private float _offsetY;
    private int _currentPlayerHP;

    private Vector3 _shakeOffset;
    private Vector3 _followPosition;

    private bool _wasFalling;
    private bool _isFreeze;

    private float _fallStartY;

    void Start()
    {
        _player = FindObjectOfType<Player>();
        _playerRigid = _player.GetComponent<Rigidbody2D>();

        _currentPlayerHP = _player.GetHP();

        _offsetY = transform.position.y - _player.transform.position.y;

        _followPosition = transform.position;
    }

    void LateUpdate()
    {
        _ShakeCheck();
        _FallLandingCheck();

        if (!_isFreeze)
        {
            FollowPlayer();
        }
    }

    private void FollowPlayer()
    {
        float playerY = _player.transform.position.y;
        float velocityY = _playerRigid.velocity.y;

        float lookAhead = 0f;

        if (velocityY > 0.1f)
        {
            lookAhead = _lookAheadUp;
        }
        else if (velocityY < -0.1f)
        {
            lookAhead = -_lookAheadDown;
        }

        float targetY = playerY + _offsetY + lookAhead;

        Vector3 targetPos = new Vector3(
            transform.position.x,
            targetY,
            transform.position.z
        );

        _followPosition = Vector3.Lerp(
            _followPosition,
            targetPos,
            _followSpeed * Time.deltaTime
        );

        transform.position = _followPosition + _shakeOffset;
    }

    private void _ShakeCheck()
    {
        if (_currentPlayerHP != _player.GetHP())
        {
            _currentPlayerHP = _player.GetHP();
            StartCoroutine(_Shake());
        }
    }

    private void _FallLandingCheck()
    {
        float velocityY = _playerRigid.velocity.y;

        // 落下開始
        if (!_wasFalling && velocityY < -0.1f)
        {
            _wasFalling = true;
            _fallStartY = _player.transform.position.y;
        }

        // 着地
        if (_wasFalling && velocityY >= 0)
        {
            float fallDistance = _fallStartY - _player.transform.position.y;

            if (fallDistance >= _fallHeight)
            {
                StartCoroutine(_HighFallCamera());
            }

            _wasFalling = false;
        }
    }

    IEnumerator _HighFallCamera()
    {
        _isFreeze = true;

        Rigidbody2D rigid = _player.GetComponent<Rigidbody2D>();

        float originalGravity = rigid.gravityScale;

        rigid.velocity = Vector2.zero;
        rigid.gravityScale = 0;

        StartCoroutine(_player.FreezePlayer(_freezeTime));

        StartCoroutine(_Shake());

        yield return new WaitForSeconds(_freezeTime);

        rigid.gravityScale = originalGravity;

        float timer = 0;

        while (timer < 1f)
        {
            FollowPlayer();
            timer += Time.deltaTime * _recoverSpeed;
            yield return null;
        }

        _isFreeze = false;
    }

    IEnumerator _Shake()
    {
        float timer = 0f;

        while (timer < _shakeTime)
        {
            _shakeOffset = new Vector3(
                Random.Range(-_shakeMagnitude, _shakeMagnitude),
                Random.Range(-_shakeMagnitude, _shakeMagnitude),
                0
            );

            timer += Time.deltaTime;

            yield return null;
        }

        _shakeOffset = Vector3.zero;
    }
}