using UnityEngine;

public class GhostManager : MonoBehaviour
{
    public static GhostManager Instance { get; private set; }

    private const string GhostSaveKey = "TOP_GHOST_DATA";

    public GhostRunData TopGhostData { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadTopGhost();
    }

    public void SaveTopGhost(GhostRunData data)
    {
        if (data == null || data.frames == null || data.frames.Count == 0) return;

        TopGhostData = data;

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(GhostSaveKey, json);
        PlayerPrefs.Save();
    }

    public void LoadTopGhost()
    {
        if (!PlayerPrefs.HasKey(GhostSaveKey))
        {
            TopGhostData = null;
            return;
        }

        string json = PlayerPrefs.GetString(GhostSaveKey);
        TopGhostData = JsonUtility.FromJson<GhostRunData>(json);
    }

    public void ClearTopGhost()
    {
        TopGhostData = null;
        PlayerPrefs.DeleteKey(GhostSaveKey);
        PlayerPrefs.Save();
    }
}