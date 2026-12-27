using System.Text;
using TMPro;
using UnityEngine;

public class RankingUI : MonoBehaviour
{
    [SerializeField] private GameObject _rankingPanel;
    [SerializeField] private TextMeshProUGUI _rankingText;
    [SerializeField] private GameObject _outOfRankTextObject;

    private void Start()
    {
        RefreshRanking();
    }

    private void OnEnable()
    {
        RefreshRanking();
    }

    public void RefreshRanking(int latestRank = -1)
    {
        if (_rankingText == null || RankingManager.Instance == null) return;

        StringBuilder sb = new StringBuilder();
        var rankingList = RankingManager.Instance.RankingList;

        for (int i = 0; i < 10; i++)
        {
            if (i < rankingList.Count)
            {
                var data = rankingList[i];
                int minute = Mathf.FloorToInt(data.clearTime / 60f);
                int second = Mathf.FloorToInt(data.clearTime % 60f);

                sb.AppendLine(
                    $"{i + 1}b{data.playerName} ‚³‚ñb{minute:00}:{second:00}sb{data.height:F1}m"
                );
            }
            else
            {
                sb.AppendLine($"{i + 1}b---b--:--sb---.-m");
            }
        }

        _rankingText.text = sb.ToString();

        if (_outOfRankTextObject != null)
        {
            _outOfRankTextObject.SetActive(latestRank > 10);
        }
    }

    public void ShowRanking(int latestRank = -1)
    {
        RefreshRanking(latestRank);

        if (_rankingPanel != null)
        {
            _rankingPanel.SetActive(true);
        }
    }

    public void HideRanking()
    {
        if (_rankingPanel != null)
        {
            _rankingPanel.SetActive(false);
        }
    }

    public void ToggleRanking()
    {
        if (_rankingPanel == null) return;

        bool nextActive = !_rankingPanel.activeSelf;
        _rankingPanel.SetActive(nextActive);

        if (nextActive)
        {
            RefreshRanking();
        }
    }
}