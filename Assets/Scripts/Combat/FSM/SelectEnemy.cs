using UnityEngine;
using System.Collections.Generic;

public class SelectEnemy : State
{
    private Team TeamSelf => _sm.Character.Team;
    private List<Character> _enemies;
    private Character _closestEnemy;
    public SelectEnemy(StateMachine machine) : base(machine)
    {
        _enemies = _sm.CharacterFactory.GetTeam(TeamSelf.GetOppositeTeam());
    }

    public override void Enter(EnterParams enterParams = null)
    {
        _closestEnemy = GetClosestEnemy();
        _sm.Events.TgrIdle();
        if (_closestEnemy != null)
        {
            var moveParams = new MoveToEnemy.MoveToEnemyEnterParams
            {
                Target = _closestEnemy.transform
            };
            _sm.Target = _closestEnemy;
            _sm.ChangeState<MoveToEnemy>(moveParams);
        }
    }

    public override void Update() { }
    public override void Exit() { }

    private Character GetClosestEnemy()
    {
        Character closest = null;
        float closestDistance = float.MaxValue;
        Vector3 selfPosition = _sm.transform.position;

        foreach (Character enemy in _enemies)
        {
            if (enemy == null) continue;

            float distance = Vector3.Distance(selfPosition, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemy;
            }
        }

        return closest;
    }
}
