using System.Collections.Generic;
using UnityEngine;

public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance { get; private set; }

    private const int MaxRankCount = 10;
    private const string SaveKey = "RANKING_DATA_JSON";

    [System.Serializable]
    public class RankData
    {
        public string playerName;
        public float clearTime;
        public float height;
    }

    [System.Serializable]
    private class RankDataList
    {
        public List<RankData> ranks = new List<RankData>();
    }

    private List<RankData> _rankingList = new List<RankData>();

    public IReadOnlyList<RankData> RankingList => _rankingList;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadRanking();
    }

    public bool TryAddRecord(string playerName, float clearTime, float height, out int rank)
    {
        RankData newData = new RankData
        {
            playerName = string.IsNullOrWhiteSpace(playerName) ? "ななし" : playerName,
            clearTime = clearTime,
            height = height
        };

        _rankingList.Add(newData);
        SortRanking();

        rank = _rankingList.IndexOf(newData) + 1;

        if (_rankingList.Count > MaxRankCount)
        {
            _rankingList.RemoveRange(MaxRankCount, _rankingList.Count - MaxRankCount);
        }

        SaveRanking();

        return rank <= MaxRankCount;
    }

    private void SortRanking()
    {
        _rankingList.Sort((a, b) =>
        {
            int heightCompare = b.height.CompareTo(a.height);
            if (heightCompare != 0) return heightCompare;

            return a.clearTime.CompareTo(b.clearTime);
        });
    }

    private void SaveRanking()
    {
        RankDataList wrapper = new RankDataList();
        wrapper.ranks = _rankingList;

        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    private void LoadRanking()
    {
        _rankingList.Clear();

        if (!PlayerPrefs.HasKey(SaveKey))
        {
            return;
        }

        string json = PlayerPrefs.GetString(SaveKey);
        RankDataList wrapper = JsonUtility.FromJson<RankDataList>(json);

        if (wrapper != null && wrapper.ranks != null)
        {
            _rankingList = wrapper.ranks;
            SortRanking();

            if (_rankingList.Count > MaxRankCount)
            {
                _rankingList.RemoveRange(MaxRankCount, _rankingList.Count - MaxRankCount);
            }
        }
    }

    public void ClearRanking()
    {
        _rankingList.Clear();
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();

        Debug.Log("ランキングをリセットしました");
    }

    public void ResetAllRecords()
    {
        ClearRanking();

        if (GhostManager.Instance != null)
        {
            GhostManager.Instance.ClearTopGhost();
            Debug.Log("ゴースト記録もリセットしました");
        }

        RefreshAllRankingUI();
    }

    private void RefreshAllRankingUI()
    {
        RankingUI[] rankingUIs = FindObjectsOfType<RankingUI>(true);

        foreach (RankingUI rankingUI in rankingUIs)
        {
            rankingUI.RefreshRanking();
        }
    }
}