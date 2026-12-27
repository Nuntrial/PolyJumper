using UnityEngine;

public class KanaBoardGenerator : MonoBehaviour
{
    [SerializeField] private GameObject _kanaButtonPrefab;

    private readonly string[] _kanaList =
    {
        "Ç†","Ç¢","Ç§","Ç¶","Ç®",
        "Ç©","Ç´","Ç≠","ÇØ","Ç±",
        "Ç≥","Çµ","Ç∑","Çπ","Çª",
        "ÇΩ","Çø","Ç¬","Çƒ","Ç∆",
        "Ç»","Ç…","Ç ","ÇÀ","ÇÃ",
        "ÇÕ","Ç–","Ç”","Ç÷","ÇŸ",
        "Ç‹","Ç›","Çﬁ","Çﬂ","Ç‡",
        "Ç‚","Ç‰","ÇÊ",
        "ÇÁ","ÇË","ÇÈ","ÇÍ","ÇÎ",
        "ÇÌ","Ç","ÇÒ",
        "ÅJ","ÅK"
    };

    private void Start()
    {
        GenerateBoard();
    }

    private void GenerateBoard()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < _kanaList.Length; i++)
        {
            GameObject obj = Instantiate(_kanaButtonPrefab, transform);
            KanaButton kanaButton = obj.GetComponent<KanaButton>();

            if (kanaButton != null)
            {
                kanaButton.Initialize(_kanaList[i]);
            }
        }
    }
}