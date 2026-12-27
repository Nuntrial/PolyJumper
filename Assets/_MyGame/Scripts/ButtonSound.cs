using UnityEngine;

public class ButtonSound : MonoBehaviour
{
    [SerializeField] private AudioClip _clickSE;

    public void PlayClickSE()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySE(_clickSE);
        }
    }
}