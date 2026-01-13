using System.Collections.Generic;
using UnityEngine;

public class SelectedDeckUI : MonoBehaviour
{
    [SerializeField] private DeckManager _deckManager;
    //[SerializeField] private Image[] _images; old
    [SerializeField] private CardModelSwitcher[] _modelSwitcher;

    public void UpdateCardsList(IReadOnlyList<Card> cards)
    {
        for (int i = 0; i < _modelSwitcher.Length; i++)
        {
            if (i < cards.Count) _modelSwitcher[i].CardModelEnable(cards[i].name);

            if (i < cards.Count)
            {
                _modelSwitcher[i].gameObject.SetActive(true);
                _modelSwitcher[i].CardModelEnable(cards[i].name);
            }
            else
            {
                _modelSwitcher[i].DisableCardsModels();
                _modelSwitcher[i].gameObject.SetActive(false);
            }
        }
    }

    /* public void UpdateCardsList(IReadOnlyList<Card> cards)
    {
        for (int i = 0; i < _images.Length; i++)
        {
            if (i < cards.Count)
            {
                _images[i].sprite = cards[i].sprite;
                _images[i].enabled = true;
            }
            else
            {
                _images[i].sprite = null;
                _images[i].enabled = false;
            }
        }
    } old */
}