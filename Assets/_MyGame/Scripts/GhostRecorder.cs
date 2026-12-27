using System.Collections.Generic;
using UnityEngine;

public class GhostRecorder : MonoBehaviour
{
    [SerializeField] private float _recordInterval = 0.05f;

    private List<GhostFrameData> _frames = new List<GhostFrameData>();
    private float _timer = 0f;
    private float _elapsed = 0f;
    private SpriteRenderer _spriteRenderer;

    public IReadOnlyList<GhostFrameData> Frames => _frames;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (MainManager.Instance == null) return;
        if (!MainManager.Instance.IsPlaying()) return;

        _elapsed += Time.deltaTime;
        _timer += Time.deltaTime;

        if (_timer >= _recordInterval)
        {
            _timer = 0f;

            bool faceRight = true;
            if (_spriteRenderer != null)
            {
                faceRight = transform.eulerAngles.y == 0f;
            }

            _frames.Add(new GhostFrameData
            {
                time = _elapsed,
                position = transform.position,
                faceRight = faceRight
            });
        }
    }

    public GhostRunData CreateRunData(string playerName, float clearTime, float height)
    {
        GhostRunData data = new GhostRunData
        {
            playerName = playerName,
            clearTime = clearTime,
            height = height,
            frames = new List<GhostFrameData>(_frames)
        };

        return data;
    }
}