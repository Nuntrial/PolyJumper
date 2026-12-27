using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private string _gameSceneName = "GameScene";

    public void StartGame()
    {
        Debug.Log("スタートボタンが押されました");
        Time.timeScale = 1f;
        SceneManager.LoadScene(_gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("ゲームを終了しました");
    }
}