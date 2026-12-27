using UnityEngine;

public class GemController : MonoBehaviour
{
    [SerializeField] private ScreenFlash _screenFlash;
    [SerializeField] private AudioClip _getSE;

    private Animator _animator;
    private bool _isCollected = false;

    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isCollected) return;
        if (!collision.CompareTag("Player")) return;

        _isCollected = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySE(_getSE);
        }

        if (_animator != null)
        {
            _animator.SetBool("PlayerTouch", true);
        }

        if (_screenFlash != null)
        {
            _screenFlash.PlayFlash();
        }

        Invoke(nameof(CallGameClear), 0.8f);
    }



    private void CallGameClear()
{
    if (MainManager.Instance != null)
    {
        MainManager.Instance.GameClear();
    }
}

    System.Collections.IEnumerator ClearSequence()
    {
        yield return new WaitForSeconds(0.8f);

        if (MainManager.Instance != null)
        {
            MainManager.Instance.GameClear();
        }

        //gameObject.SetActive(false);
    }
}