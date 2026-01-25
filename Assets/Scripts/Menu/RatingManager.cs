using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RatingManager : MonoBehaviour
{
    [SerializeField] private Text _resultText;
    private void Start()
    {
        InitRating();
    }

    private void InitRating()
    {
        string uri = UrlLibrary.MAIN + UrlLibrary.GET_RATING;
        var data = new Dictionary<string, string>()
        {
            {"userID", UserInfo.Instance.ID.ToString()}
        };
        
        Network.Instance.Post(uri, data, Success, Error);
    }

    private void Error(string obj)
    {
        Debug.LogError(obj);
    }

    private void Success(string obj)
    {
        string[] result = obj.Split('|');
        if (result.Length != 3)
        {
            Error("result.Length != 3 / " + obj);
            return;
        }

        if (result[0] != "OK")
        {
            Error("Result error" + obj);
            return;
        }

        _resultText.text = $"<color=green>{result[1]}</color> : <color=red>{result[2]}</color>";
    }
}
