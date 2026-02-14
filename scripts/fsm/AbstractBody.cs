using Godot;

namespace godotlearning.scripts.fsm;

public abstract partial class AbstractBody : CharacterBody2D, IChangeDirection, IGetFieldType<AnimatedSprite2D>
{
    public abstract void ChangeDirection(int value);
    public abstract AnimatedSprite2D GetValue();
}