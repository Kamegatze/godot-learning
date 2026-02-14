using System;
using System.Collections.Generic;
using Godot;

namespace godotlearning.scripts.fsm;

public partial class FSM : Node
{
	private readonly Dictionary<string, State> _states = new Dictionary<string, State>();
	private string _currentState;
	private State _currentStateNode;
	private string _previousState;

	public override void _Ready()
	{
		var parent = GetParent();
		foreach (var child in GetChildren())
		{
			if (child is State state)
			{
				_states.Add(state.Name.ToString().ToLower(), state);
				state.FSM = this;
				if (parent is AbstractBody abstractBody)
				{
					state.Object = abstractBody;
				}
			}
		}
	}

	public void Update(double delta)
	{
	   if (_currentState == null)
		{
			return;
		} 
		_currentStateNode.Update(delta);
	}

	public void PhysicsUpdate(double delta)
	{
		if (_currentState == null)
		{
			return;
		}
		_currentStateNode.PhysicsUpdate(delta);
	}

	public void ChangeState(string nextState)
	{
		if (_currentState != null)
		{
			_currentStateNode.Exit();
		}

		_previousState = _currentState;
		_currentState = nextState;
		_currentStateNode = _states[nextState];
		_currentStateNode.Enter();
	}
}
