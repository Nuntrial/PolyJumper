using TMPro;
using UnityEngine;

public class NameFollowUI : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _worldOffset = new Vector3(0f, 1.5f, 0f);
    [SerializeField] private TextMeshProUGUI _nameText;

    private Camera _mainCamera;
    private RectTransform _rectTransform;
    private Canvas _canvas;
    private RectTransform _canvasRectTransform;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();

        if (_canvas != null)
        {
            _canvasRectTransform = _canvas.GetComponent<RectTransform>();
        }
    }

    private void Start()
    {
        _mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (_target == null || _mainCamera == null || _canvas == null || _canvasRectTransform == null) return;

        Vector3 worldPos = _target.position + _worldOffset;
        Vector3 screenPos = _mainCamera.WorldToScreenPoint(worldPos);

        // ÉJÉÅÉâÇÃå„ÇÎÇ»ÇÁîÒï\é¶
        if (screenPos.z < 0f)
        {
            if (_nameText != null)
            {
                _nameText.enabled = false;
            }
            return;
        }

        if (_nameText != null)
        {
            _nameText.enabled = true;
        }

        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvasRectTransform,
            screenPos,
            _canvas.worldCamera,
            out localPos
        );

        _rectTransform.localPosition = localPos;
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    public void SetName(string displayName)
    {
        if (_nameText != null)
        {
            _nameText.text = displayName;
        }
    }
}