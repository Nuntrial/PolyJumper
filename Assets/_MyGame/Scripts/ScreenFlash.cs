using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFlash : MonoBehaviour
{
    [SerializeField] private Image _flashImage;
    [SerializeField] private float _flashMaxAlpha = 0.8f;
    [SerializeField] private float _fadeInTime = 0.05f;
    [SerializeField] private float _fadeOutTime = 0.2f;

    private Coroutine _flashCoroutine;

    private void Awake()
    {
        if (_flashImage != null)
        {
            Color color = _flashImage.color;
            color.a = 0f;
            _flashImage.color = color;
        }
    }

    public void PlayFlash()
    {
        if (_flashImage == null) return;

        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
        }

        _flashCoroutine = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        Color color = _flashImage.color;

        float time = 0f;
        while (time < _fadeInTime)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / _fadeInTime);

            color.a = Mathf.Lerp(0f, _flashMaxAlpha, t);
            _flashImage.color = color;

            yield return null;
        }

        time = 0f;
        while (time < _fadeOutTime)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / _fadeOutTime);

            color.a = Mathf.Lerp(_flashMaxAlpha, 0f, t);
            _flashImage.color = color;

            yield return null;
        }

        color.a = 0f;
        _flashImage.color = color;
        _flashCoroutine = null;
    }
}