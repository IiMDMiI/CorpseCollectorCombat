using UnityEditor.Experimental.GraphView;
using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    public abstract void Init();
}
public class BowAttack : Weapon
{
    [SerializeField] private StateMachine _sm;
    [SerializeField] private Projectile _arrowPrefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private float _speed = 10;
    [SerializeField] private float _angle = 45;
    public override void Init()
    {
        _sm.Events.Attack += (target, damage) =>
        {
            //TODO: Use object pool later
            Vector3 direction = target.Transform.position - _spawnPoint.position;
            direction.y = 0;
            Projectile arrow = Instantiate(_arrowPrefab, _spawnPoint.position, Quaternion.LookRotation(direction.normalized, Vector3.up));
            arrow.Init(target, _speed, damage, _angle).Forget();
        };
    }
}

