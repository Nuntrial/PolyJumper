using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _scoreText;

    private Player _player;

    private float _highestHeight;
    private float _startHeight;

    void Start()
    {
        _player = FindObjectOfType<Player>();

        // ゲーム開始地点
        _startHeight = _player.transform.position.y;
    }

    void Update()
    {
        _scoreText.text = "HEIGHT : " + Mathf.FloorToInt(_highestHeight).ToString();

        UpdateHeightScore();
    }

    private void UpdateHeightScore()
    {
        float currentHeight = _player.transform.position.y - _startHeight;

        if (currentHeight > _highestHeight)
        {
            _highestHeight = currentHeight;
        }
    }

    public float GetScore()
    {
        return _highestHeight;
    }
}