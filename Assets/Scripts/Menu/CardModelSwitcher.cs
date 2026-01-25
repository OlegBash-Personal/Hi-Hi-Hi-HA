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
                case "Archer":
                    return 0;
                case "SnowGolem":
                    return 1;
                case "Warrior":
                    return 2;
                case "HellArcher":
                    return 3;
                case "HellGolem":
                    return 4;
                case "HellWarrior":
                    return 5;
                case "BlueWarrior":
                    return 6;
                case "GreenWarrior":
                    return 7;
                case "ShadowWarrior":
                    return 8;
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
