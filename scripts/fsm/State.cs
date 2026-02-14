using Godot;

namespace godotlearning.scripts.fsm;

public abstract partial class State : Node
{
	private FSM _fsm;

	public FSM FSM
	{
		get
		{
			return _fsm;
		}
		set
		{
			_fsm = value;
		}
	}
	private AbstractBody _object;

	public AbstractBody Object
	{
		get { return _object;}
		set { _object = value;}
	}
	
	public abstract void Enter();

	public void Update(double delta)
	{

	}

	public abstract void PhysicsUpdate(double delta);
	
	public void Exit()
	{
		
	}

	public void ChangeState(string state)
	{
		_fsm.ChangeState(state);
	}
}