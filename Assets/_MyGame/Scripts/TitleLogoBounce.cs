using System.Collections;
using UnityEngine;

public class TitleLogoBounce : MonoBehaviour
{
    [Header("開始位置オフセット（右上からどれだけ離すか）")]
    [SerializeField] private Vector2 _startOffset = new Vector2(500f, 250f);

    [Header("着地までの時間")]
    [SerializeField] private float _moveDuration = 0.9f;

    [Header("バウンド回数")]
    [SerializeField] private int _bounceCount = 3;

    [Header("最初のバウンドの強さ")]
    [SerializeField] private float _firstBounceHeight = 90f;

    [Header("バウンド減衰率（0.5～0.7くらい推奨）")]
    [SerializeField] private float _bounceDamping = 0.55f;

    [Header("浮き上がり量")]
    [SerializeField] private float _floatHeight = 20f;

    [Header("浮き演出時間")]
    [SerializeField] private float _floatDuration = 0.22f;

    [Header("縮小時の倍率")]
    [SerializeField] private float _shrinkScale = 0.92f;

    [Header("縮小→拡大の時間")]
    [SerializeField] private float _scaleDuration = 0.18f;

    [Header("開始時の待機時間")]
    [SerializeField] private float _startDelay = 0.15f;

    private RectTransform _rectTransform;
    private Vector2 _targetAnchoredPos;
    private Vector3 _targetScale;
    private Coroutine _animationCoroutine;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _targetAnchoredPos = _rectTransform.anchoredPosition;
        _targetScale = _rectTransform.localScale;
    }

    private void OnEnable()
    {
        if (_animationCoroutine != null)
        {
            StopCoroutine(_animationCoroutine);
        }

        _animationCoroutine = StartCoroutine(PlayTitleAnimation());
    }

    private IEnumerator PlayTitleAnimation()
    {
        yield return new WaitForSecondsRealtime(_startDelay);

        // 開始位置を右上外側へ
        Vector2 startPos = _targetAnchoredPos + _startOffset;
        _rectTransform.anchoredPosition = startPos;
        _rectTransform.localScale = _targetScale;

        // 1. 右上から入ってくる
        float time = 0f;
        while (time < _moveDuration)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / _moveDuration);

            // 少し勢いのある減速
            float eased = EaseOutCubic(t);
            _rectTransform.anchoredPosition = Vector2.Lerp(startPos, _targetAnchoredPos, eased);

            yield return null;
        }

        _rectTransform.anchoredPosition = _targetAnchoredPos;

        // 2. 着地後の減衰バウンド
        float currentHeight = _firstBounceHeight;

        for (int i = 0; i < _bounceCount; i++)
        {
            yield return StartCoroutine(BounceOnce(currentHeight, 0.22f + i * 0.03f));
            currentHeight *= _bounceDamping;
        }

        _rectTransform.anchoredPosition = _targetAnchoredPos;

        // 3. 少し浮いて
        yield return StartCoroutine(MoveTo(
            _targetAnchoredPos,
            _targetAnchoredPos + Vector2.up * _floatHeight,
            _floatDuration
        ));

        // 4. 浮いたまま縮小→拡大
        yield return StartCoroutine(ScaleTo(
            _targetScale,
            _targetScale * _shrinkScale,
            _scaleDuration
        ));

        yield return StartCoroutine(ScaleTo(
            _targetScale * _shrinkScale,
            _targetScale,
            _scaleDuration
        ));

        // 5. 下がって元位置へ
        yield return StartCoroutine(MoveTo(
            _targetAnchoredPos + Vector2.up * _floatHeight,
            _targetAnchoredPos,
            _floatDuration
        ));

        _rectTransform.anchoredPosition = _targetAnchoredPos;
        _rectTransform.localScale = _targetScale;
        _animationCoroutine = null;
    }

    private IEnumerator BounceOnce(float height, float duration)
    {
        Vector2 basePos = _targetAnchoredPos;
        Vector2 topPos = basePos + Vector2.up * height;

        // 上に跳ねる
        float timeUp = 0f;
        float upDuration = duration * 0.42f;

        while (timeUp < upDuration)
        {
            timeUp += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(timeUp / upDuration);
            float eased = EaseOutQuad(t);

            _rectTransform.anchoredPosition = Vector2.Lerp(basePos, topPos, eased);
            yield return null;
        }

        // 落ちる
        float timeDown = 0f;
        float downDuration = duration * 0.58f;

        while (timeDown < downDuration)
        {
            timeDown += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(timeDown / downDuration);
            float eased = EaseInQuad(t);

            _rectTransform.anchoredPosition = Vector2.Lerp(topPos, basePos, eased);
            yield return null;
        }

        _rectTransform.anchoredPosition = basePos;
    }

    private IEnumerator MoveTo(Vector2 from, Vector2 to, float duration)
    {
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / duration);
            float eased = EaseInOutSine(t);

            _rectTransform.anchoredPosition = Vector2.Lerp(from, to, eased);
            yield return null;
        }

        _rectTransform.anchoredPosition = to;
    }

    private IEnumerator ScaleTo(Vector3 from, Vector3 to, float duration)
    {
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / duration);
            float eased = EaseInOutSine(t);

            _rectTransform.localScale = Vector3.Lerp(from, to, eased);
            yield return null;
        }

        _rectTransform.localScale = to;
    }

    private float EaseOutCubic(float t)
    {
        return 1f - Mathf.Pow(1f - t, 3f);
    }

    private float EaseOutQuad(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }

    private float EaseInQuad(float t)
    {
        return t * t;
    }

    private float EaseInOutSine(float t)
    {
        return -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f;
    }
}