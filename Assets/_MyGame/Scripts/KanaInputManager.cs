using TMPro;
using UnityEngine;

public class KanaInputManager : MonoBehaviour
{
    public static KanaInputManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI _nameDisplayText;

    private string _currentName = "";
    private const int MaxLength = 10;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateNameText();
    }

    public void AddCharacter(string kana)
    {
        if (kana == "゛")
        {
            AddDakuten();
            return;
        }

        if (kana == "゜")
        {
            AddHandakuten();
            return;
        }

        if (_currentName.Length >= MaxLength) return;

        _currentName += kana;
        UpdateNameText();
    }

    public void DeleteCharacter()
    {
        if (_currentName.Length == 0) return;

        _currentName = _currentName.Substring(0, _currentName.Length - 1);
        UpdateNameText();
    }

    public void ClearAll()
    {
        _currentName = "";
        UpdateNameText();
    }

    public string GetCurrentName()
    {
        if (string.IsNullOrWhiteSpace(_currentName))
        {
            return "ななし";
        }

        return _currentName;
    }

    private void UpdateNameText()
    {
        if (_nameDisplayText == null) return;

        if (string.IsNullOrEmpty(_currentName))
        {
            _nameDisplayText.text = "なまえをいれてね";
        }
        else
        {
            _nameDisplayText.text = _currentName;
        }
    }

    private void AddDakuten()
    {
        if (_currentName.Length == 0) return;

        char last = _currentName[_currentName.Length - 1];
        string converted = ConvertDakuten(last);

        if (string.IsNullOrEmpty(converted)) return;

        _currentName = _currentName.Substring(0, _currentName.Length - 1) + converted;
        UpdateNameText();
    }

    private void AddHandakuten()
    {
        if (_currentName.Length == 0) return;

        char last = _currentName[_currentName.Length - 1];
        string converted = ConvertHandakuten(last);

        if (string.IsNullOrEmpty(converted)) return;

        _currentName = _currentName.Substring(0, _currentName.Length - 1) + converted;
        UpdateNameText();
    }

    private string ConvertDakuten(char c)
    {
        switch (c)
        {
            case 'か': return "が";
            case 'き': return "ぎ";
            case 'く': return "ぐ";
            case 'け': return "げ";
            case 'こ': return "ご";

            case 'さ': return "ざ";
            case 'し': return "じ";
            case 'す': return "ず";
            case 'せ': return "ぜ";
            case 'そ': return "ぞ";

            case 'た': return "だ";
            case 'ち': return "ぢ";
            case 'つ': return "づ";
            case 'て': return "で";
            case 'と': return "ど";

            case 'は': return "ば";
            case 'ひ': return "び";
            case 'ふ': return "ぶ";
            case 'へ': return "べ";
            case 'ほ': return "ぼ";

            case 'う': return "ゔ";
        }

        return "";
    }

    private string ConvertHandakuten(char c)
    {
        switch (c)
        {
            case 'は': return "ぱ";
            case 'ひ': return "ぴ";
            case 'ふ': return "ぷ";
            case 'へ': return "ぺ";
            case 'ほ': return "ぽ";
        }

        return "";
    }
}