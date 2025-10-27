using System;
using UnityEngine;

public class Fight : State
{
    private Transform _model;
    private float _attackInterval = 1f; // Default 1 second
    private float _lastAttackTime = 0f;
    public bool IsUsingDefaultAttack;
    
    public Fight(StateMachine machine) : base(machine)
    {
        _model = machine.transform;
    }

    public override void Enter(EnterParams enterParams = null)
    {
        _lastAttackTime = 0f;    
    }
    public override void Update()
    {
        if (_sm.Target == null || !_sm.Character.IsAlive || !_sm.IsCloseToTarget)
        {
            _sm.ChangeState<SelectEnemy>();
            return;
        }
        
        Vector3 direction = _sm.Target.transform.position - _sm.transform.position;
        direction.y = 0;
        _sm.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);


        if (Time.time - _lastAttackTime >= _attackInterval / _sm.Stats.AttackSpeed)
            PerformAttack();
    }

    private void PerformAttack()
    {
        if (IsUsingDefaultAttack)
            UseDefaultAttack();
        
        _sm.Events.TgrAttack(_sm.Target, CalculateDamage(_sm.Stats.Damage));
        _lastAttackTime = Time.time;
    }

    private void UseDefaultAttack()
    {
        int damage = CalculateDamage(_sm.Stats.Damage);
        _sm.Target.TakeDamage(damage);
    }

    private int CalculateDamage(int damage)
    {
        return damage;
    }

    public override void Exit() { }
}