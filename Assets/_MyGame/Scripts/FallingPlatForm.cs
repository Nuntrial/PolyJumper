using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [Header("落下開始までの待機時間")]
    [SerializeField] private float _fallDelay = 1f;

    [Header("消えるまでの時間")]
    [SerializeField] private float _fadeOutDuration = 0.6f;

    [Header("再出現までの待機時間")]
    [SerializeField] private float _respawnDelay = 3f;

    [Header("点滅回数")]
    [SerializeField] private int _blinkCount = 2;

    [Header("1回の点滅時間")]
    [SerializeField] private float _blinkDuration = 0.25f;

    [Header("落下時の重力")]
    [SerializeField] private float _fallGravity = 1.5f;

    private Rigidbody2D _rigid;
    private Collider2D _collider;
    private SpriteRenderer _spriteRenderer;

    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private Color _startColor;

    private bool _isActivated = false;
    private Coroutine _sequenceCoroutine;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _startPosition = transform.position;
        _startRotation = transform.rotation;

        if (_spriteRenderer != null)
        {
            _startColor = _spriteRenderer.color;
        }
    }

    private void Start()
    {
        ResetPlatformImmediate();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isActivated) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        // プレイヤーが上から乗った時だけ反応
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                ActivatePlatform();
                break;
            }
        }
    }

    private void ActivatePlatform()
    {
        if (_isActivated) return;

        _isActivated = true;

        if (_sequenceCoroutine != null)
        {
            StopCoroutine(_sequenceCoroutine);
        }

        _sequenceCoroutine = StartCoroutine(FallSequence());
    }

    private IEnumerator FallSequence()
    {
        // ここではまだ落とさない
        yield return new WaitForSeconds(_fallDelay);

        // 当たり判定を消す
        if (_collider != null)
        {
            _collider.enabled = false;
        }

        // 落下開始
        if (_rigid != null)
        {
            _rigid.bodyType = RigidbodyType2D.Dynamic;
            _rigid.gravityScale = _fallGravity;
        }

        // 徐々に透明にする
        float timer = 0f;
        while (timer < _fadeOutDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / _fadeOutDuration);

            SetAlpha(Mathf.Lerp(1f, 0f, t));
            yield return null;
        }

        SetAlpha(0f);

        // 一定時間待つ
        yield return new WaitForSeconds(_respawnDelay);

        // 元に戻す
        ResetTransformOnly();

        // 2回点滅
        for (int i = 0; i < _blinkCount; i++)
        {
            yield return StartCoroutine(FadeAlpha(0f, 1f, _blinkDuration));
            yield return StartCoroutine(FadeAlpha(1f, 0f, _blinkDuration));
        }

        // 最後に完全表示
        yield return StartCoroutine(FadeAlpha(0f, 1f, _blinkDuration));

        if (_collider != null)
        {
            _collider.enabled = true;
        }

        _isActivated = false;
        _sequenceCoroutine = null;
    }

    private IEnumerator FadeAlpha(float from, float to, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration);

            SetAlpha(Mathf.Lerp(from, to, t));
            yield return null;
        }

        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        if (_spriteRenderer == null) return;

        Color color = _spriteRenderer.color;
        color.a = alpha;
        _spriteRenderer.color = color;
    }


    private void ResetTransformOnly()
    {
        transform.position = _startPosition;
        transform.rotation = _startRotation;

        if (_rigid != null)
        {
            _rigid.bodyType = RigidbodyType2D.Kinematic;

            _rigid.velocity = Vector2.zero;
            _rigid.angularVelocity = 0f;

            _rigid.gravityScale = 0f;
        }
    }

    private void ResetPlatformImmediate()
    {
        ResetTransformOnly();

        if (_collider != null)
        {
            _collider.enabled = true;
        }

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _startColor;
        }

        _isActivated = false;
    }
}