using UnityEngine;

public class GemClear : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (MainManager.Instance != null)
        {
            MainManager.Instance.GameClear();
        }

        gameObject.SetActive(false);
    }
}