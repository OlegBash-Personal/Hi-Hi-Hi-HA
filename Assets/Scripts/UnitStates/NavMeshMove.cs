using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "EnterName_NavMeshMove", menuName = "UnitState/NavMeshMove")]
public class NavMeshMove : UnitState
{
    private NavMeshAgent _agent;
    private bool _targetIsEnemy;
    private Tower _nearestTower;

    public override void Constructor(Unit unit)
    {
        base.Constructor(unit);

        _targetIsEnemy = _unit.isEnemy == false;

        _agent = _unit.GetComponent<NavMeshAgent>();
        if (_agent == null) Debug.LogError("Failed to find NavMeshAgent component for character: " + unit.name);

        _agent.speed = _unit.parameters.speed;
        _agent.radius = _unit.parameters.modelRadius;
        _agent.stoppingDistance = _unit.parameters.startAttackDistance;
    }

    public override void Init()
    {
        Vector3 unitPosition = _unit.transform.position;
        _nearestTower = MapInfo.Instance.GetNearestTower(in unitPosition, _targetIsEnemy);

        _agent.SetDestination(_nearestTower.transform.position);
    }

    public override void Run()
    {
        if (MapInfo.Instance.GameOver() == "EnemyWin" || MapInfo.Instance.GameOver() == "PlayerWin" || MapInfo.Instance.GameOver() == "NoWinner")
        {
            Debug.Log("Боевой клич: " + MapInfo.Instance.GameOver());
            _unit.enabled = false;
            return;
        } 

        if (TryAttackTower()) return;
        if (TryAttadckUnit()) return;
    }

    private bool TryAttackTower()
    {
        float distanceToTarget = _nearestTower.GetDistance(_unit.transform.position);
        if (distanceToTarget <= _unit.parameters.startAttackDistance)
        {
            _unit.SetState(UnitStateType.Attack);
            return true;
        }
        return false;
    }

    private bool TryAttadckUnit()
    {
        bool hasEnemy = MapInfo.Instance.TryGetNearestUnit(_unit.transform.position, _targetIsEnemy, out Unit enemy, out float distance);
        if (!hasEnemy) return false;

        if (_unit.parameters.startChaseDistance >= distance)
        {
            _unit.SetState(UnitStateType.Chase);
            return true;
        }

        return false;
    }

    public override void Finish()
    {
        _agent.SetDestination(_unit.transform.position);
    }
}
