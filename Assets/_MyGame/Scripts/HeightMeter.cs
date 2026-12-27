using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HeightMeter : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] Transform player;

    [Header("高度表示")]
    [SerializeField] TextMeshProUGUI heightText;

    [Header("ゲージ")]
    [SerializeField] RectTransform gaugeFill;

    [Header("ステージ最大高度")]
    [SerializeField] float stageMaxHeight = 200f;

    [Header("ゲージ最大高さ")]
    [SerializeField] float gaugeMaxHeight = 420f;

    float maxHeight;

    void Update()
    {
        UpdateHeight();
    }

    void UpdateHeight()
    {
        if (player == null) return;

        float playerHeight = Mathf.Clamp(player.position.y, 0f, stageMaxHeight);

        if (playerHeight > maxHeight)
        {
            maxHeight = playerHeight;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        int meter = Mathf.FloorToInt(maxHeight);

        heightText.text = meter + "m";

        float ratio = Mathf.Clamp01(maxHeight / stageMaxHeight);
        float height = ratio * gaugeMaxHeight;

        gaugeFill.sizeDelta = new Vector2(
            gaugeFill.sizeDelta.x,
            height
        );
    }
}