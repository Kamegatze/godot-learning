using Godot;
using godotlearning.scripts.fsm;

namespace godotlearning.scripts.player;

public partial class Player : CharacterBody2D, IGetFieldType<AnimatedSprite2D>
{

	private AnimatedSprite2D _animatedSprite2D;
	private FSM _fsm;
	
	
	private int _direction;

	public AnimatedSprite2D GetValue()
	{
		return _animatedSprite2D;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_fsm = GetNode<FSM>("FSM");
		_fsm.ChangeState("idle");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		
		_fsm.PhysicsUpdate(delta);
		var xInput = Input.GetAxis("btn_left", "btn_right");
		ChangeDirection((int)xInput);

		if (Input.IsActionJustPressed("btn_jump") && IsOnFloor())
		{
			Velocity = Velocity with { Y = -300 };
			_animatedSprite2D.Play("jump");
		}
		else if (!IsOnFloor() && Velocity.Y >= 0)
		{
			_animatedSprite2D.Play("fall");
		}
		else if (xInput == 0 && IsOnFloor())
		{
			_animatedSprite2D.Play("idle");
		}
		else if (IsOnFloor())
		{
			_animatedSprite2D.Play("run");
		}

		Velocity = Velocity with { X = xInput * 90 };
		Velocity = Velocity with { Y = (float)(Velocity.Y + 900 * delta) };
		MoveAndSlide();
	}

	private void ChangeDirection(int value)
	{
		if (value == 0 || value == _direction)
		{
			return;
		}
		_direction = value;
		_animatedSprite2D.FlipH = value == -1;
	}
}
