using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TimerManager : MonoBehaviour
{
    [Header("制限時間（秒）")]
    [SerializeField] private float timeLimit = 120f;

    [Header("タイマーUI")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("ラスト5秒表示")]
    [SerializeField] private Image countImage;
    [SerializeField] private Sprite[] countSprites;

    private float currentTime;
    private int lastSecond = -1;
    private bool isTimeUp = false;

    private void Start()
    {
        currentTime = timeLimit;

        if (countImage != null)
            countImage.gameObject.SetActive(false);

        UpdateTimerUI();
    }

    private void Update()
    {
        if (MainManager.Instance != null)
        {
            if (!MainManager.Instance.IsPlaying()) return;
        }

        UpdateTimer();
    }

    private void UpdateTimer()
    {
        if (isTimeUp) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isTimeUp = true;

            UpdateTimerUI();

            if (countImage != null)
                countImage.gameObject.SetActive(false);

            if (MainManager.Instance != null)
            {
                MainManager.Instance.TimeUp();
            }

            return;
        }

        UpdateTimerUI();
        UpdateLastCountdown();
    }

    private void UpdateTimerUI()
    {
        int minute = Mathf.FloorToInt(currentTime / 60f);
        int second = Mathf.CeilToInt(currentTime % 60f);

        if (second == 60)
        {
            minute += 1;
            second = 0;
        }

        if (timerText != null)
            timerText.text = minute.ToString("00") + ":" + second.ToString("00");
    }

    private void UpdateLastCountdown()
    {
        // 例:
        // 4.8秒 -> 5 を表示
        // 3.8秒 -> 4 を表示
        // 0.8秒 -> 1 を表示
        int displaySecond = Mathf.CeilToInt(currentTime);

        if (displaySecond <= 5 && displaySecond >= 1)
        {
            if (lastSecond != displaySecond)
            {
                lastSecond = displaySecond;

                if (countImage != null && countSprites != null && countSprites.Length >= 5)
                {
                    // Element0=5, Element1=4, Element2=3, Element3=2, Element4=1
                    countImage.sprite = countSprites[5 - displaySecond];
                    countImage.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            if (countImage != null)
                countImage.gameObject.SetActive(false);
        }
    }

    public void ResetTimer()
    {
        currentTime = timeLimit;
        lastSecond = -1;
        isTimeUp = false;

        if (countImage != null)
            countImage.gameObject.SetActive(false);

        UpdateTimerUI();
    }
    public float GetCurrentTime()
    {
        return currentTime;
    }

    public float GetElapsedTime()
    {
        return timeLimit - currentTime;
    }
}