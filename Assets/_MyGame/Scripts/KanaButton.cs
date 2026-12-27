using TMPro;
using UnityEngine;

public class KanaButton : MonoBehaviour
{
    [SerializeField] private string _kana;
    [SerializeField] private TextMeshProUGUI _label;

    public void Initialize(string kana)
    {
        _kana = kana;

        if (_label != null)
        {
            _label.text = kana;
        }
    }

    public void OnClickButton()
    {
        if (KanaInputManager.Instance != null)
        {
            KanaInputManager.Instance.AddCharacter(_kana);
        }
    }
}