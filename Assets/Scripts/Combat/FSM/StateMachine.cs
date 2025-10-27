using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;
using System;


public class StatesEventBus 
{
    public event Action Walk;
    public event Action<IDamageable, int> Attack;
    public event Action Idle;

    public void TgrWalk() => Walk?.Invoke(); //Tgr is a Trigger
    public void TgrAttack(IDamageable target, int damage) => Attack?.Invoke(target, damage);
    public void TgrIdle() => Idle?.Invoke();
}

[RequireComponent(typeof(Character), typeof(NavMeshAgent))]
public class StateMachine : MonoBehaviour
{ 
    
    public Character Character => _character;
    
    private Dictionary<Type, State> _states;
    private State _currentState;
    private NavMeshAgent _agent;
    private Character _character;
    [HideInInspector] public Character Target;
    public State CurrentState => _currentState;
    public CharacterStats Stats => Character.Stats;
    public bool IsCloseToTarget => Vector3.Distance(Target.transform.position, _agent.transform.position) <= Stats.AttackRange;
    public StatesEventBus Events { get; private set; }
    private CharacterFactory _characterFactory; //TODO: replace factory with characters provider  ot smt like this
    public CharacterFactory CharacterFactory => _characterFactory;
    [SerializeField] private string _stateDebugString;
    [SerializeField] private bool _isUsingDefaultAttack = true;
    private Dictionary<Type, State> CollectStates()
    {
        return new Dictionary<Type, State>()
        {
            { typeof(SelectEnemy), new SelectEnemy(this) },
            { typeof(MoveToEnemy), new MoveToEnemy(this, _agent) },
            { typeof(Fight), new Fight(this) }
        };
    }
    public void Initialize(CharacterFactory factory)
    {
        _characterFactory = factory;
        Events = new StatesEventBus();
        _character = GetComponent<Character>();
        _agent = GetComponent<NavMeshAgent>();
        _states = CollectStates();

        var fight = _states[typeof(Fight)] as Fight;
        fight.IsUsingDefaultAttack = _isUsingDefaultAttack;
    }

    void Start()
    {
        ChangeState<SelectEnemy>(); //TODO fix this hack
    }


    private void Update()
    {
        _currentState?.Update();
    }

    public void ChangeState<T>(State.EnterParams enterParams = null) where T : State
    {
        if (_states.ContainsKey(typeof(T)))
        {
            _currentState?.Exit();
            _currentState = _states[typeof(T)];
            _currentState.Enter(enterParams);
            _stateDebugString = _currentState.ToString();
        }
        else
        {
            Debug.LogError($"State {typeof(T)} not found!");
        }
    }
}

