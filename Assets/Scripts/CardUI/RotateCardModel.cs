using UnityEngine;

public class RotateCardModel : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 50f;
    private RectTransform rectTransform;

    void Start() => rectTransform = GetComponent<RectTransform>();

    void Update() => rectTransform.Rotate(new Vector3(0, rotationSpeed * Time.deltaTime, 0));
}
