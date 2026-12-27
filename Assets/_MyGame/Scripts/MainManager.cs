using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance { get; private set; }

    public enum GameState
    {
        GameStart,
        Playing,
        GameOver,
        TimeUp,
        GameClear
    }

    [Header("現在のゲーム状態")]
    [SerializeField] private GameState _currentState = GameState.GameStart;

    [Header("UI")]
    [SerializeField] private GameObject _countDownUI;
    [SerializeField] private GameObject _gameOverUI;
    [SerializeField] private GameObject _timeUpUI;
    [SerializeField] private GameObject _gameClearUI;
    [SerializeField] private GameObject _backToTitleButton;

    [Header("TimeUp演出")]
    [SerializeField] private float _timeUpDisplayTime = 2f;

    [Header("GameClear演出")]
    [SerializeField] private float _gameClearWaitTime = 0.5f;
    [SerializeField] private float _gameClearDisplayTime = 2f;

    [Header("ランキング表示")]
    [SerializeField] private RankingUI _resultRankingUI;

    [Header("演出SE")]
    [SerializeField] private AudioClip _gameOverSE;
    [SerializeField] private AudioClip _timeUpSE;
    [SerializeField] private AudioClip _gameClearSE;

    [Header("記録管理")]
    [SerializeField] private TimerManager _timerManager;
    [SerializeField] private HeightManager _heightManager;

    [Header("ゴースト")]
    [SerializeField] private GhostRecorder _ghostRecorder;
    [SerializeField] private GameObject _ghostPrefab;
    [SerializeField] private Transform _ghostSpawnPoint;
    [SerializeField] private NameFollowUI _playerNameUI;
    [SerializeField] private NameFollowUI _ghostNameUI;

    [Header("終了時に隠すUI")]
    [SerializeField] private GameObject _playerNameObject;
    [SerializeField] private GameObject _ghostNameObject;
    [SerializeField] private GameObject _timerUIObject;

    private int _latestRank = -1;
    private bool _latestRankIn = false;
    private bool _isRecordSaved = false;

    private GameObject _player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            _player = player.gameObject;
        }

        _UpdateUI();
        _HandleState();

        SetupPlayerNameUI();
        SpawnTopGhost();
    }

    private void Update()
    {
        _CheckGameOver();
    }

    private void _CheckGameOver()
    {
        if (_currentState != GameState.Playing) return;
        if (_player != null) return;

        GameOver();
    }

    public void ChangeState(GameState newState)
    {
        if (_currentState == GameState.GameOver ||
            _currentState == GameState.TimeUp ||
            _currentState == GameState.GameClear)
        {
            return;
        }

        _currentState = newState;
        _UpdateUI();
        _HandleState();
    }

    private void _UpdateUI()
    {
        if (_countDownUI != null)
            _countDownUI.SetActive(_currentState == GameState.GameStart);

        if (_gameOverUI != null)
            _gameOverUI.SetActive(_currentState == GameState.GameOver);

        if (_timeUpUI != null && _currentState != GameState.TimeUp)
            _timeUpUI.SetActive(false);

        if (_gameClearUI != null && _currentState != GameState.GameClear)
            _gameClearUI.SetActive(false);

        if (_backToTitleButton != null)
        {
            bool showBackButton = _currentState == GameState.GameOver;
            _backToTitleButton.SetActive(showBackButton);
        }
    }

    private void _HandleState()
    {
        switch (_currentState)
        {
            case GameState.GameStart:
                Time.timeScale = 0f;
                break;

            case GameState.Playing:
                Time.timeScale = 1f;
                break;

            case GameState.GameOver:
                Time.timeScale = 0f;
                break;

            case GameState.TimeUp:
                Time.timeScale = 0f;
                StartCoroutine(TimeUpSequence());
                break;

            case GameState.GameClear:
                Time.timeScale = 0f;
                StartCoroutine(GameClearSequence());
                break;
        }
    }

    private IEnumerator TimeUpSequence()
    {
        if (_timeUpUI != null)
        {
            _timeUpUI.SetActive(true);
        }

        if (_backToTitleButton != null)
        {
            _backToTitleButton.SetActive(false);
        }

        yield return new WaitForSecondsRealtime(_timeUpDisplayTime);

        if (_timeUpUI != null)
        {
            _timeUpUI.SetActive(false);
        }

        if (_resultRankingUI != null)
        {
            _resultRankingUI.ShowRanking(_latestRank);
        }

        if (_backToTitleButton != null)
        {
            _backToTitleButton.SetActive(true);
        }
    }

    private IEnumerator GameClearSequence()
    {
        if (_backToTitleButton != null)
        {
            _backToTitleButton.SetActive(false);
        }

        yield return new WaitForSecondsRealtime(_gameClearWaitTime);

        if (_gameClearUI != null)
        {
            _gameClearUI.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(_gameClearDisplayTime);

        if (_gameClearUI != null)
        {
            _gameClearUI.SetActive(false);
        }

        if (_resultRankingUI != null)
        {
            _resultRankingUI.ShowRanking(_latestRank);
        }

        if (_backToTitleButton != null)
        {
            _backToTitleButton.SetActive(true);
        }
    }

    private void SaveResult()
    {
        if (_isRecordSaved) return;
        _isRecordSaved = true;

        string playerName = "ななし";
        float elapsedTime = 0f;
        float maxHeight = 0f;

        if (PlayerNameManager.Instance != null)
        {
            playerName = PlayerNameManager.Instance.PlayerName;
        }

        if (_timerManager != null)
        {
            elapsedTime = _timerManager.GetElapsedTime();
        }

        if (_heightManager != null)
        {
            maxHeight = _heightManager.MaxHeight;
        }

        if (RankingManager.Instance != null)
        {
            _latestRankIn = RankingManager.Instance.TryAddRecord(playerName, elapsedTime, maxHeight, out _latestRank);

            Debug.Log("今回の順位: " + _latestRank);
            Debug.Log(_latestRankIn ? "ランクインしました" : "圏外でした");
        }

        if (_latestRank == 1 && _ghostRecorder != null && PlayerNameManager.Instance != null)
        {
            GhostRunData ghostData = _ghostRecorder.CreateRunData(
                PlayerNameManager.Instance.PlayerName,
                elapsedTime,
                maxHeight
            );

            Debug.Log("Ghost保存: 名前 = " + ghostData.playerName);
            Debug.Log("Ghost保存: frames数 = " + (ghostData.frames != null ? ghostData.frames.Count : 0));

            if (GhostManager.Instance != null)
            {
                GhostManager.Instance.SaveTopGhost(ghostData);
            }
            else
            {
                Debug.Log("Ghost保存失敗: GhostManager.Instance が null");
            }
        }
    }

    public void StartGame()
    {
        ChangeState(GameState.Playing);
    }

    public void GameOver()
    {
        if (_currentState == GameState.GameOver ||
            _currentState == GameState.TimeUp ||
            _currentState == GameState.GameClear) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySE(_gameOverSE);
        }

        HideGameplayUI();
        StopBGM();
        SaveResult();
        ChangeState(GameState.GameOver);

        if (_resultRankingUI != null)
        {
            _resultRankingUI.ShowRanking(_latestRank);
        }
    }

    public void TimeUp()
    {
        if (_currentState == GameState.GameOver ||
            _currentState == GameState.TimeUp ||
            _currentState == GameState.GameClear) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySE(_timeUpSE);
        }

        HideGameplayUI();
        StopBGM();
        SaveResult();
        ChangeState(GameState.TimeUp);
    }

    public void GameClear()
    {
        if (_currentState == GameState.GameOver ||
            _currentState == GameState.TimeUp ||
            _currentState == GameState.GameClear) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySE(_gameClearSE);
        }

        HideGameplayUI();
        StopBGM();
        SaveResult();
        ChangeState(GameState.GameClear);
    }

    public void BackToTitle()
    {
        if (_resultRankingUI != null)
        {
            _resultRankingUI.HideRanking();
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScene");
    }

    public bool IsPlaying()
    {
        return _currentState == GameState.Playing;
    }

    private void StopBGM()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBGM();
        }
    }

    private void SetupPlayerNameUI()
    {
        if (_playerNameUI == null || _player == null)
        {
            Debug.Log("PlayerNameUI設定失敗: _playerNameUI または _player が null");
            return;
        }

        string playerName = "ななし";
        if (PlayerNameManager.Instance != null)
        {
            playerName = PlayerNameManager.Instance.PlayerName;
        }

        _playerNameUI.SetTarget(_player.transform);
        _playerNameUI.SetName(playerName);
    }

    private void SpawnTopGhost()
    {
        if (_ghostPrefab == null)
        {
            Debug.Log("Ghost生成失敗: _ghostPrefab が未設定");
            return;
        }

        if (GhostManager.Instance == null)
        {
            Debug.Log("Ghost生成失敗: GhostManager.Instance が null");
            return;
        }

        if (GhostManager.Instance.TopGhostData == null)
        {
            Debug.Log("Ghost生成中止: TopGhostData が null");
            return;
        }

        if (GhostManager.Instance.TopGhostData.frames == null || GhostManager.Instance.TopGhostData.frames.Count == 0)
        {
            Debug.Log("Ghost生成中止: frames が空");
            return;
        }

        Debug.Log("Ghost読み込み成功: 名前 = " + GhostManager.Instance.TopGhostData.playerName);
        Debug.Log("Ghost読み込み成功: frames数 = " + GhostManager.Instance.TopGhostData.frames.Count);

        Vector3 spawnPos = _ghostSpawnPoint != null
            ? _ghostSpawnPoint.position
            : GhostManager.Instance.TopGhostData.frames[0].position;

        GameObject ghostObj = Instantiate(_ghostPrefab, spawnPos, Quaternion.identity);
        GhostPlayer ghostPlayer = ghostObj.GetComponent<GhostPlayer>();

        if (ghostPlayer != null)
        {
            ghostPlayer.Initialize(GhostManager.Instance.TopGhostData);

            if (_ghostNameUI != null)
            {
                _ghostNameUI.SetTarget(ghostObj.transform);
                _ghostNameUI.SetName(ghostPlayer.GhostName);
            }
            else
            {
                Debug.Log("Ghost名前表示失敗: _ghostNameUI が未設定");
            }
        }
        else
        {
            Debug.Log("Ghost生成失敗: GhostPlayer コンポーネントが見つからない");
        }
    }


    private void HideGameplayUI()
    {
        if (_playerNameObject != null)
        {
            _playerNameObject.SetActive(false);
        }

        if (_ghostNameObject != null)
        {
            _ghostNameObject.SetActive(false);
        }

        if (_timerUIObject != null)
        {
            _timerUIObject.SetActive(false);
        }
    }
}