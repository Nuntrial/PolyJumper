using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleFlowManager : MonoBehaviour
{
    [Header("タイトル側UI")]
    [SerializeField] private GameObject _startButton;
    [SerializeField] private GameObject _scoreButton;
    [SerializeField] private GameObject _rankingPanel;
    [SerializeField] private GameObject _titleLogo;

    [Header("名前入力UI")]
    [SerializeField] private GameObject _nameInputPanel;

    [Header("確認UI")]
    [SerializeField] private GameObject _confirmPanel;
    [SerializeField] private TextMeshProUGUI _confirmText;

    [Header("遷移先シーン名")]
    [SerializeField] private string _gameSceneName = "GameScene";
    [SerializeField] private GameObject _rankingCloseArea;

    [SerializeField] private RankingUI _rankingUI;

    public void ToggleRankingPanel()
    {
        if (_rankingUI == null) return;

        bool willOpen = _rankingPanel != null && !_rankingPanel.activeSelf;

        _rankingUI.ToggleRanking();

        if (_rankingCloseArea != null)
        {
            _rankingCloseArea.SetActive(willOpen);
        }
    }

    public void OpenNameInputPanel()
    {
        HideRankingPanel();

        if (_nameInputPanel != null) _nameInputPanel.SetActive(true);
        if (_confirmPanel != null) _confirmPanel.SetActive(false);

        if (_startButton != null) _startButton.SetActive(false);
        if (_scoreButton != null) _scoreButton.SetActive(false);
        if (_titleLogo != null) _titleLogo.SetActive(false);
    }

    public void BackToTitle()
    {
        if (_nameInputPanel != null) _nameInputPanel.SetActive(false);
        if (_confirmPanel != null) _confirmPanel.SetActive(false);

        if (_startButton != null) _startButton.SetActive(true);
        if (_scoreButton != null) _scoreButton.SetActive(true);
        if (_titleLogo != null) _titleLogo.SetActive(true);

        HideRankingPanel();
    }

    public void OpenConfirmPanel()
    {
        if (_confirmPanel != null)
        {
            _confirmPanel.SetActive(true);
        }

        if (_confirmText != null && KanaInputManager.Instance != null)
        {
            _confirmText.text = KanaInputManager.Instance.GetCurrentName() + " さんでいいですか？";
        }
    }

    public void CloseConfirmPanel()
    {
        if (_confirmPanel != null)
        {
            _confirmPanel.SetActive(false);
        }
    }

    public void StartGame()
    {
        if (PlayerNameManager.Instance != null && KanaInputManager.Instance != null)
        {
            PlayerNameManager.Instance.SetPlayerName(KanaInputManager.Instance.GetCurrentName());
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(_gameSceneName);
    }

    public void HideRankingPanel()
    {
        if (_rankingPanel != null)
        {
            _rankingPanel.SetActive(false);
        }

        if (_rankingCloseArea != null)
        {
            _rankingCloseArea.SetActive(false);
        }
    }
}