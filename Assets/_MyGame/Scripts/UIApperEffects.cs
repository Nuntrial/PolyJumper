using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class UIAppearEffect : MonoBehaviour
{
    [Header("演出時間")]
    [SerializeField] private float _duration = 0.25f;

    [Header("開始スケール")]
    [SerializeField] private float _startScale = 0.85f;

    private CanvasGroup _canvasGroup;
    private RectTransform _rectTransform;
    private Vector3 _defaultScale;
    private Coroutine _playCoroutine;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = GetComponent<RectTransform>();
        _defaultScale = _rectTransform.localScale;
    }

    private void OnEnable()
    {
        if (_playCoroutine != null)
        {
            StopCoroutine(_playCoroutine);
        }

        _playCoroutine = StartCoroutine(PlayEffect());
    }

    private IEnumerator PlayEffect()
    {
        float time = 0f;

        _canvasGroup.alpha = 0f;
        _rectTransform.localScale = _defaultScale * _startScale;

        while (time < _duration)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / _duration);

            _canvasGroup.alpha = t;
            _rectTransform.localScale = Vector3.Lerp(
                _defaultScale * _startScale,
                _defaultScale,
                t
            );

            yield return null;
        }

        _canvasGroup.alpha = 1f;
        _rectTransform.localScale = _defaultScale;
        _playCoroutine = null;
    }
}