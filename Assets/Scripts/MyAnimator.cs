using UnityEngine;

public class MyAnimator : MonoBehaviour
{
    [SerializeField] private StateMachine _sm;
    private Animator _animator;
    public void Init()
    {
        _animator = GetComponent<Animator>();
        _sm.Events.Idle += () => _animator.CrossFadeInFixedTime("Idle", 0.2f);
        _sm.Events.Walk += () => _animator.CrossFadeInFixedTime("Walk", 0.2f);
        _sm.Events.Attack += (_, _) => _animator.CrossFadeInFixedTime("Attack", 0.2f);
    }
}



