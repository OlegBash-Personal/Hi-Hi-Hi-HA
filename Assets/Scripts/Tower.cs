using UnityEngine;

[RequireComponent(typeof(Health))]
public class Tower : MonoBehaviour, IHealth
{
    [field: SerializeField] public Health health { get; private set; }
    [field: SerializeField] public float _radius { get; private set; } = 2f;

    [field: SerializeField] public bool isKing { get; private set; }

    public float GetDistance(in Vector3 point) => Vector3.Distance(transform.position, point) - _radius;
}
