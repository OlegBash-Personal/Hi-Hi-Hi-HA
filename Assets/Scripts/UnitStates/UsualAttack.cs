using UnityEngine;

[CreateAssetMenu(fileName = "EnterName_UsualAttack", menuName = "UnitState/UsualAttack")]
public class UsualAttack : UnitState
{
    [SerializeField] private float _damage = 1.5f;
    [SerializeField] private float _delay = 1f;
    private float _time;
    private float _stopAttackDistance;
    private bool _targetIsEnemy;
    private Health _target;
    public override void Constructor(Unit unit)
    {
        base.Constructor(unit);

        _targetIsEnemy = _unit.isEnemy == false;
    }

    public override void Init()
    {
        if (!TryFindTarget(out _stopAttackDistance))
        {
            _unit.SetState(UnitStateType.Default);
            return;
        }

        _time = 0;
        _unit.transform.LookAt(_target.transform.position);
    }

    public override void Run()
    {
        if (MapInfo.Instance.GameOver() == "EnemyWin" || MapInfo.Instance.GameOver() == "PlayerWin" || MapInfo.Instance.GameOver() == "NoWinner")
        {
            Debug.Log("Боевой клич: " + MapInfo.Instance.GameOver());
            _unit.enabled = false;
            return;
        } 

        _time += Time.deltaTime;
        if (_time < _delay) return;
        _time -= _delay;

        if (_target == null)
        {
            _unit.SetState(UnitStateType.Default);
            return;
        }

        float distanceToTarget = Vector3.Distance(_target.transform.position, _unit.transform.position);
        if (distanceToTarget > _stopAttackDistance) _unit.SetState(UnitStateType.Chase);

        _target.ApplyDamage(_damage);
    }

    public override void Finish()
    {

    }

    private bool TryFindTarget(out float stopAttackDistance)
    {
        Vector3 unitPosition = _unit.transform.position;

        bool hasEnemy = MapInfo.Instance.TryGetNearestUnit(unitPosition, _targetIsEnemy, out Unit enemy, out float distance);
        if (hasEnemy && distance - enemy.parameters.modelRadius <= _unit.parameters.startAttackDistance)
        {
            _target = enemy.health;
            stopAttackDistance = _unit.parameters.stopAttackDistance + enemy.parameters.modelRadius;
            return true;
        }

        Tower targetTower = MapInfo.Instance.GetNearestTower(unitPosition, _targetIsEnemy);
        if (targetTower.GetDistance(unitPosition) <= _unit.parameters.startAttackDistance)
        {
            _target = targetTower.health;
            stopAttackDistance = _unit.parameters.stopAttackDistance + targetTower._radius;
            return true;
        }

        stopAttackDistance = 0;

        return false;
    }
}
