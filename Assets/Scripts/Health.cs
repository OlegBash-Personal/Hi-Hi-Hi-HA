using UnityEngine;

public class Health : MonoBehaviour
{
    [field: SerializeField] public float max { get; private set; } = 10f;
    private float _current;

    [SerializeField] private SpriteRenderer healthLine;

    private void Start()
    {
        _current = max;
    }

    public void ApplyDamage(float value)
    {
        _current -= value;
        if (_current < 0) Destroy(gameObject);

        if(healthLine != null) healthLine.size = new Vector2(2f * (_current / max), 0.5f);
    }
}

interface IHealth
{
    Health health { get; }
}
