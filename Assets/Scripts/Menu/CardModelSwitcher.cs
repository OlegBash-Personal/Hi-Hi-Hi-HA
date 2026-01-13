using UnityEngine;

public class CardModelSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] cardModels;

    public void CardModelEnable(string name)
    {
        int CardIndex()
        {
            switch (name)
            {
                case "Warrior":
                    return 0;
                case "HellWarrior":
                    return 1;
                case "Archer":
                    return 2;
                case "HellArcher":
                    return 3;
                case "Golem":
                    return 4;
                case "HellGolem":
                    return 5;
                default:
                    return 0;
            }
        }

        DisableCardsModels();

        cardModels[CardIndex()].SetActive(true);
    }

    public void DisableCardsModels()
    {
        for (int i = 0; i < cardModels.Length; i++) cardModels[i].SetActive(false);
    }
}
