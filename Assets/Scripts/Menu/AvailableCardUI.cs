using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.UI;

public class AvailableCardUI : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private Color _availableColor;
    [SerializeField] private Color _selectedColor;
    [SerializeField] private Color _lockedColor;
    private CardStateType _currentState = CardStateType.none;
    [SerializeField] private CardSelector _selector;
    [SerializeField] private int _id;
    #region Editor
#if UNITY_EDITOR
    //[SerializeField] private Image _image; old
    [SerializeField] private CardModelSwitcher _modelSwitcher;

    public void Create(CardSelector selector, Card card, int id)
    {
        _selector = selector;
        _id = id;
        //_image.sprite = card.sprite; old
        _modelSwitcher.CardModelEnable(card.name);
        _text.text = card.name;
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
    #endregion
    public void SetState(CardStateType state)
    {
        _currentState = state;

        switch (state)
        {
            case CardStateType.none:
                break;
            case CardStateType.Available:
                _text.color = _availableColor;
                break;
            case CardStateType.Selected:
                _text.color = _selectedColor;
                break;
            case CardStateType.Locked:
                _text.color = _lockedColor;
                break;
            default:
                break;
        }
    }
    public void Click()
    {
        switch (_currentState)
        {
            case CardStateType.Available:
                _selector.SelectCard(_id);
                SetState(CardStateType.Selected);
                break;
            case CardStateType.Selected:
                break;
            case CardStateType.Locked:
                break;
            default:
                break;
        }
    }

    public enum CardStateType
    {
        none = 0,
        Available = 1,
        Selected = 2,
        Locked = 3
    }
}