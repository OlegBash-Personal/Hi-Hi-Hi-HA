using UnityEngine;
using UnityEngine.EventSystems;

public class CardController : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [SerializeField] private CardModelSwitcher _image;
    [SerializeField] private float _dragSize = 1f;
    private bool _isDragging = false;
    private Vector3 _startPosition;
    private CardManager _manager;
    private int _index;

    [SerializeField] private Camera _camera;

    public void Init(CardManager manager, int index, string name)
    {
        _manager = manager;
        _index = index;
        _startPosition = transform.localPosition;

        SetSprite(name);
    }

    public void SetSprite(string name) => _image.CardModelEnable(name);

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (false) return;
        _isDragging = true;

        transform.localScale = Vector3.one * _dragSize;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDragging) return;

        Vector3 mousePosition = Input.mousePosition;
        mousePosition = _camera.ScreenToWorldPoint(mousePosition);

        transform.position = new Vector3(mousePosition.x, mousePosition.y, 3);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_isDragging) return;
        _isDragging = false;

        _manager.Release(_index, eventData.position);

        transform.localPosition = _startPosition;
        transform.localScale = Vector3.one;
    }
}
