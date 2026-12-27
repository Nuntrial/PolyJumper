using UnityEngine;

public class HeightManager : MonoBehaviour
{
    [SerializeField] private Transform _player;

    [Header("‹L˜^‚Å‚«‚éÅ‘å‚“x")]
    [SerializeField] private float _stageMaxHeight = 100f;

    private float _maxHeight;

    public float MaxHeight => _maxHeight;

    private void Start()
    {
        if (_player != null)
        {
            _maxHeight = Mathf.Clamp(_player.position.y, 0f, _stageMaxHeight);
        }
    }

    private void Update()
    {
        if (_player == null) return;

        float currentHeight = Mathf.Clamp(_player.position.y, 0f, _stageMaxHeight);

        if (currentHeight > _maxHeight)
        {
            _maxHeight = currentHeight;
        }
    }
}