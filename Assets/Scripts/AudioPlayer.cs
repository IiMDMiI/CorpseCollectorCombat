using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    [SerializeField] private StateMachine _sm;
    [SerializeField] private AudioSource _as;
    public void Init()
    {   
        _sm.Events.Attack += (_, _) => {
            _as.pitch = Random.Range(0.9f, 1.1f);
            _as.Play();
        };
    }
}



