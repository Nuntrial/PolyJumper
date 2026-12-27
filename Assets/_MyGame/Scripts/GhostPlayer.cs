using System.Collections.Generic;
using UnityEngine;

public class GhostPlayer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Animator _animator;

    private List<GhostFrameData> _frames;
    private int _currentIndex = 0;
    private float _elapsed = 0f;
    private bool _isPlaying = false;

    public string GhostName { get; private set; } = "ÉSÅ[ÉXÉg";

    public void Initialize(GhostRunData data)
    {
        if (data == null || data.frames == null || data.frames.Count == 0) return;

        GhostName = data.playerName;
        _frames = data.frames;
        _currentIndex = 0;
        _elapsed = 0f;
        _isPlaying = true;

        transform.position = _frames[0].position;
        ApplyFacing(_frames[0].faceRight);
    }

    private void Update()
    {
        if (!_isPlaying || _frames == null || _frames.Count == 0) return;
        if (MainManager.Instance == null) return;
        if (!MainManager.Instance.IsPlaying()) return;

        _elapsed += Time.deltaTime;

        while (_currentIndex < _frames.Count - 1 && _frames[_currentIndex + 1].time <= _elapsed)
        {
            _currentIndex++;
        }

        transform.position = _frames[_currentIndex].position;
        ApplyFacing(_frames[_currentIndex].faceRight);
        UpdateAnimation();
    }

    private void ApplyFacing(bool faceRight)
    {
        if (_spriteRenderer == null) return;

        transform.eulerAngles = faceRight ? Vector3.zero : new Vector3(0f, 180f, 0f);
    }

    private void UpdateAnimation()
    {
        if (_animator == null) return;

        if (_currentIndex <= 0) return;

        Vector3 prev = _frames[_currentIndex - 1].position;
        Vector3 current = _frames[_currentIndex].position;

        float moveX = current.x - prev.x;
        float moveY = current.y - prev.y;

        _animator.SetBool("Walk", Mathf.Abs(moveX) > 0.01f);
        _animator.SetBool("Jump", moveY > 0.01f);
    }
}