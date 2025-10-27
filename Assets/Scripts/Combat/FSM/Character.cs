using System;
using UnityEngine;
using UnityEngine.AI;

public enum Team
{
    Player,
    Enemy
}
public static class TeamExtensions
{
    public static Team GetOppositeTeam(this Team team)
    {
        return team switch
        {
            Team.Player => Team.Enemy,
            Team.Enemy => Team.Player,
            _ => throw new ArgumentOutOfRangeException(nameof(team), team, null)
        };
    }
}

public interface IDamageable
{
    public void TakeDamage(int damage);
    public Transform Transform { get; }
    public Transform[] AttackPoints { get; }
    public Vector3 Velocity { get; }
    public IDamageable Target  { get; }
}
public class Character : MonoBehaviour, IDamageable
{
    [SerializeField] private Team _team;
    [SerializeField] private CharacterStats stats;
    [SerializeField] private Transform[] _attackPoints;
    [SerializeField] private NavMeshAgent _agent;
    public Team Team => _team;
    public CharacterStats Stats => stats;
    public bool IsEngagedInCombat => _sm.CurrentState is Fight;
    public bool IsAlive => _health > 0;

    public Transform Transform => transform;
    public Transform[] AttackPoints => _attackPoints;

    public Vector3 Velocity => _agent.velocity;

    public IDamageable Target => this;

    public event Action<Character> Died;
    public event Action<int> WasDamaged;

    [SerializeField] private int _health;
    [SerializeField] private Weapon _weapon;
    [SerializeField] private AudioPlayer _audioPlayer;
    private StateMachine _sm;
    public void Init(Team team, CharacterFactory factory)
    {
        _team = team;
        _health = Stats.MaxHealth;
        _sm = GetComponent<StateMachine>();
        _sm.Initialize(factory);
        _weapon?.Init();
        _audioPlayer.Init();
    }

    public void TakeDamage(int damage)
    {
        if (_health <= 0)
            return;

        _health -= damage;
        WasDamaged?.Invoke(_health);

        if (_health <= 0)
            Died?.Invoke(this);
    }
}