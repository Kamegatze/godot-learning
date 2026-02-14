using Godot;
using godotlearning.scripts.fsm;

namespace godotlearning.scripts.player.states;

public partial class PlayerIdleState : State
{
    public override void Enter()
    {
        Object.GetValue().Play("idle");
    }

    public override void PhysicsUpdate(double delta)
    {
        var xInput = Input.GetAxis("btn_ledt", "btn_rifht");
        Object.ChangeDirection((int)xInput);
        Object.Velocity = Object.Velocity with {X = 90 * xInput};
        Object.MoveAndSlide();
    }
}