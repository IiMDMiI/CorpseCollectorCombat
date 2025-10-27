using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting.Antlr3.Runtime;


public class Projectile : MonoBehaviour
{
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private IDamageable _target;
    [SerializeField] private AudioSource _as;
    [SerializeField] private TrailRenderer _trail;

    private int _damage;
    private Transform _targetPart;
    private CancellationTokenSource _impactCts;

    private int _ttlAfterImpactMS = 1000;
    [SerializeField] private bool _triggered;

    [SerializeField] private bool _isHoming; // without homing the arrow may hit adjacent 
    private Vector3 _previousPos;
    private Vector3 _savedRbVelocity;
    private float _savedRbSpeed;
   
    public async UniTaskVoid Init(IDamageable target, float speed, int damage, float angle = 0, float ttl = 3f)
    {
        _impactCts = new CancellationTokenSource();

        _damage = damage;
        _target = target;
        _targetPart = target.AttackPoints.GetRandomElement();

        if (angle > 0)
            LaunchAlongBallistic(target, speed, angle);
        else
        {
            Vector3 dirToTarget = (_targetPart.position - transform.position).normalized;
            _rb.isKinematic = false;
            _rb.useGravity = false;
            _rb.velocity = dirToTarget * speed;
        }

        await UniTask.Delay((int)(ttl * 1000), cancellationToken: _impactCts.Token);
        Destroy(gameObject);
    }
    private void FixedUpdate()
    {   
        if (_triggered)
            return;

        Rotate();

        if (_targetPart == null)
        {
            if (!_rb.isKinematic)
                return;
            
            _rb.velocity = _savedRbVelocity;
            _rb.isKinematic = false;
            return;
        }

        if (_isHoming)
        {
            transform.position = Vector3.MoveTowards(transform.position, _targetPart.position, Time.deltaTime * _savedRbSpeed);
            return;
        }

        if (Vector3.Distance(transform.position, _targetPart.position) < 2)
        {
            _isHoming = true;
            _savedRbVelocity = _rb.velocity;
            _savedRbSpeed = _savedRbVelocity.magnitude;
            _rb.isKinematic = true;
        }
    }
    
    private async UniTaskVoid OnTriggerEnter(Collider other)
    {
        if (_triggered) return;

        if (_isHoming)
        {
            if (!other.TryGetComponent(out IDamageable target) || target.Target != _target)
                return;

            _target.TakeDamage(_damage);
        }

        _impactCts.Cancel();
        _triggered = true;

        _rb.isKinematic = true;
        transform.SetParent(other.transform);

        _as.pitch = Random.Range(1.1f, 0.9f);
        _as.Play();

        await UniTask.Delay(_ttlAfterImpactMS, cancellationToken: gameObject.GetCancellationTokenOnDestroy());
        Destroy(gameObject);
    }

    private void OnDestroy()
    {   
        _impactCts.Cancel();
        _impactCts.Dispose();
    }

    private void LaunchAlongBallistic(IDamageable target, float speed, float angle)
    {
        Vector3 predictedPos = PredictTargetPosition(_targetPart.position, target.Velocity, speed);
        _rb.velocity = BallisticCalculator.CalculateBallisticVelocity(transform.position, predictedPos, angle);
    }
    private Vector3 PredictTargetPosition(Vector3 targetPos, Vector3 targetVelocity, float projectileSpeed)
    {
        Vector3 direction = targetPos - transform.position;
        float distance = direction.magnitude;
        float timeToTarget = distance / projectileSpeed;

        return targetPos + targetVelocity * timeToTarget;
    }
    private void Rotate()
    {
        Vector3 direction = transform.position - _previousPos;
        if (direction.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direction.normalized);
        _previousPos = transform.position;
    }
}

