using UnityEngine.AI;
using UnityEngine;


public class MoveToEnemy : State
{
    private const float ENEMY_POS_UPDATE_INTERVAL = 0.15f;
    private NavMeshAgent _agent;
    private Transform _target;

    
    private bool IsTimeUpdateDestination => Time.time - _lastUpdateTime < ENEMY_POS_UPDATE_INTERVAL;

    private float _lastUpdateTime;

    public MoveToEnemy(StateMachine machine, NavMeshAgent navAgent) : base(machine)
    {
        _agent = navAgent;
    }

    public override void Enter(EnterParams enterParams)
    {
        if (enterParams is not MoveToEnemyEnterParams myEnterParams)
        {
            Debug.LogError($"Wrong type of enterParams");
            return;
        }
        _sm.Events.TgrWalk();

        _agent.isStopped = false;
        _agent.speed = _sm.Stats.MoveSpeed;

        _target = myEnterParams.Target;
        if (_target == null)
        {
            _sm.ChangeState<SelectEnemy>();
            return;
        }

        _agent.SetDestination(_target.position);
        _lastUpdateTime = Time.time;
    }

    public override void Update()
    {
        if (_target == null)
        {
            _sm.ChangeState<SelectEnemy>();
            return;
        }

        if (_sm.IsCloseToTarget)
        {
            _sm.ChangeState<Fight>();
            return;
        }

        if (IsTimeUpdateDestination)
            return;

        _agent.SetDestination(_target.position);
        _lastUpdateTime = Time.time;
    }



    public override void Exit()
    {
        _agent.isStopped = true;
    }

    public class MoveToEnemyEnterParams : EnterParams
    {
        public Transform Target;
    }
}
