using Godot;
using System;

public partial class Ball : CharacterBody2D
{
    // Base speed
    public const float BASE_SPEED = 2;

    // Current speed multiplier
    private float SpeedMultiplier { get; set; } = 1;

    public override void _Ready()
    {
        Velocity = new Vector2(1, 1).Normalized();
    }

    // Gets the effective speed
    private float GetEffectiveSpeed()
    {
        return BASE_SPEED * SpeedMultiplier;
    }

    public override void _Process(double delta)
    {
        var collision = MoveAndCollide(Velocity * GetEffectiveSpeed());

        if (collision != null)
        {
            Velocity = Velocity.Bounce(collision.GetNormal());

            var collider = collision.GetCollider();

            if (collider is Brick) {
                (collider as Brick).OnHit();
            }
        }
    }
}
