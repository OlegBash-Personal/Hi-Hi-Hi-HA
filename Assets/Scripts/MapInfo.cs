using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapInfo : MonoBehaviour
{
    #region SingletonOneScene
    public static MapInfo Instance { get; private set; }

    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
    #endregion

    [SerializeField] private List<Tower> _enemyTowers = new List<Tower>();
    [SerializeField] private List<Tower> _playerTowers = new List<Tower>();

    [SerializeField] private List<Unit> _enemyUnits = new List<Unit>();
    [SerializeField] private List<Unit> _playerUnits = new List<Unit>();

    public bool TryGetNearestUnit(in Vector3 currentPosition, bool enemy, out Unit unit, out float distance)
    {
        //Пока на коленке для теста, не хочу потом конфликтовать с уроком. 

        _enemyUnits.RemoveAll(unit => unit == null);
        _playerUnits.RemoveAll(unit => unit == null);

        if (_enemyUnits.Count <= 0 || _playerUnits.Count <= 0)
        {
            unit = null;
            distance = 0f;
            return false;
        }

        //

        List<Unit> units = enemy ? _enemyUnits : _playerUnits;
        unit = GetNearest(currentPosition, units, out distance);

        return unit;
    }

    public Tower GetNearestTower(in Vector3 currentPosition, bool enemy)
    {
        //Пока на коленке для теста, не хочу потом конфликтовать с уроком. 

        _enemyTowers.RemoveAll(unit => unit == null);
        _playerTowers.RemoveAll(unit => unit == null);

        if (_enemyTowers.Count <= 0 || _playerTowers.Count <= 0)
        {
            return null;
        }

        //

        List<Tower> towers = enemy ? _enemyTowers : _playerTowers;

        return GetNearest(currentPosition, towers, out float distance);
    } 

    public string GameOver()
    {
        //Пока на коленке для теста, не хочу потом конфликтовать с уроком. 

        Tower enemyKing = _enemyTowers.FirstOrDefault(tower => tower.isKing);
        Tower playerKing = _playerTowers.FirstOrDefault(tower => tower.isKing);

        if(enemyKing == null && playerKing == null)
        {
            return "NoWinner";
        }
        if (enemyKing == null)
        {
            return "PlayerWin";
        }
        if (playerKing == null)
        {
            return "EnemyWin";
        }

        return "Default";

        //
    }

    private T GetNearest<T>(in Vector3 currentPosition, List<T> objects, out float distance) where T : MonoBehaviour
    {
        distance = float.MaxValue;
        if (objects.Count <= 0) return null;

        distance = Vector3.Distance(currentPosition, objects[0].transform.position);
        T nearest = objects[0];

        for (int i = 1; i < objects.Count; i++)
        {
            float tempDistance = Vector3.Distance(currentPosition, objects[i].transform.position);
            if (tempDistance > distance) continue;

            nearest = objects[i];
            distance = tempDistance;
        }

        return nearest;
    }
}
