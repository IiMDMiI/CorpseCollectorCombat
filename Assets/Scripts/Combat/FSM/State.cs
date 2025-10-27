public abstract class State
{
    protected StateMachine _sm;

    public State(StateMachine machine)
    {
        _sm = machine;
    }

    public virtual void Enter(EnterParams enterParams = null) { }
    public virtual void Update() { }
    public virtual void Exit() { }

    public class EnterParams
    {

    }
}
