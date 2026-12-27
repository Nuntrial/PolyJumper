using UnityEngine;

public class TitleBackgroundScroller : MonoBehaviour
{
    [Header("”wŒi1")]
    [SerializeField] private RectTransform _background1;

    [Header("”wŒi2")]
    [SerializeField] private RectTransform _background2;

    [Header("‰æ‘œ‚Ì‚‚³")]
    [SerializeField] private float _imageHeight = 1890f;

    [Header("ƒXƒNƒ[ƒ‹‘¬“x")]
    [SerializeField] private float _scrollSpeed = 30f;

    void Update()
    {
        Scroll(_background1);
        Scroll(_background2);
    }

    void Scroll(RectTransform target)
    {
        if (target == null) return;

        Vector2 pos = target.anchoredPosition;
        pos.y -= _scrollSpeed * Time.deltaTime;

        if (pos.y <= -_imageHeight)
        {
            pos.y += _imageHeight * 2f;
        }

        target.anchoredPosition = pos;
    }
}