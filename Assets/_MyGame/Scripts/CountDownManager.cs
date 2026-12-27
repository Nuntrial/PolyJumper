using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CountDownManager : MonoBehaviour
{
    [Header("3・2・1表示用Image")]
    [SerializeField] private Image _countImage;

    [Header("3,2,1 の順に入れる")]
    [SerializeField] private Sprite[] _startCountSprites;

    [Header("Go!表示用UI")]
    [SerializeField] private GameObject _goUI;

    [Header("開始前の待機時間")]
    [SerializeField] private float _startDelay = 0.8f;

    [Header("数字の表示時間")]
    [SerializeField] private float _numberDisplayTime = 1f;

    [Header("Go!の表示時間")]
    [SerializeField] private float _goDisplayTime = 1f;

    [SerializeField] private AudioClip _GoSE;
    private Coroutine _countCoroutine;

    private void OnEnable()
    {
        if (_countCoroutine != null)
        {
            StopCoroutine(_countCoroutine);
        }

        _countCoroutine = StartCoroutine(_CountDownCoroutine());
    }

    private void OnDisable()
    {
        if (_countCoroutine != null)
        {
            StopCoroutine(_countCoroutine);
            _countCoroutine = null;
        }
    }

    private IEnumerator _CountDownCoroutine()
    {
        while (MainManager.Instance == null)
        {
            yield return null;
        }

        if (_countImage == null)
        {
            Debug.LogError("CountDownManager: _countImage が未設定です");
            yield break;
        }

        if (_startCountSprites == null || _startCountSprites.Length < 3)
        {
            Debug.LogError("CountDownManager: _startCountSprites に3,2,1の3枚が入っていません");
            yield break;
        }

        if (_goUI != null)
        {
            _goUI.SetActive(false);
        }

        _countImage.gameObject.SetActive(false);

        // 少し間を置く
        if (_startDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(_startDelay);
        }

        _countImage.gameObject.SetActive(true);

        _countImage.color = new Color(1f, 1f, 1f, 1f);

        CanvasGroup cg = _countImage.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
        }

        // 3 → 2 → 1
        for (int i = 0; i < 3; i++)
        {
            _countImage.sprite = _startCountSprites[i];
            _countImage.SetNativeSize();

            // 念のため毎回表示状態を保証
            _countImage.gameObject.SetActive(true);

            yield return new WaitForSecondsRealtime(_numberDisplayTime);
        }

        _countImage.gameObject.SetActive(false);

        // GO!
        if (_goUI != null)
        {
            _goUI.SetActive(true);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySE(_GoSE);
            }
            yield return new WaitForSecondsRealtime(_goDisplayTime);
            _goUI.SetActive(false);
        }

        MainManager.Instance.StartGame();
        _countCoroutine = null;
    }
}