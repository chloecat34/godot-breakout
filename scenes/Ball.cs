using Godot;
using System;

public partial class Ball : CharacterBody2D
{
    // Signal for the ball going off screen
    [Signal]
    public delegate void BallOffScreenEventHandler();

    // Signal for the ball colliding with an object
    [Signal]
    public delegate void BallCollideEventHandler();

    // Base speed
    public const float BASE_SPEED = 3;

    public const float BALL_SIZE = 20;

    // Current speed multiplier
    public float SpeedMultiplier { get; set; } = 1;

    // Is the node paused?
    private bool _isPaused = false;

    public override void _Ready()
    {
        Velocity = new Vector2((float)0.5, 1).Normalized();
    }

    // Gets the effective speed
    private float GetEffectiveSpeed()
    {
        return BASE_SPEED * SpeedMultiplier;
    }

    public override void _Process(double delta)
    {
        if (_isPaused)
        {
            return;
        }

        var collision = MoveAndCollide(Velocity * GetEffectiveSpeed());

        if (collision != null)
        {
            Velocity = Velocity.Bounce(collision.GetNormal());

            var collider = collision.GetCollider();

            if (collider is Brick)
            {
                (collider as Brick).OnHit();
                EmitSignal(SignalName.BallCollide);
            }
            else if (collider is Paddle)
            {
                // Base the velocity change on the position hit (based on the middle of the ball)
                // Closest: Go straight back
                // 2nd: Go a bit to the other direction
                // 3rd: Direct bounce
                // 4th: Go a bit more in that direction
                // 5th: Go even more in that direction
                // for right
                // <15, 15-35, 35-65, 65-85, 85+
                var paddle = collider as Paddle;
                var paddlePos = paddle.Position.X; // left
                var ballPos = Position.X + BALL_SIZE / 2; // middle

                var deltaX = ballPos - paddlePos;

                if (deltaX < 15)
                {
                    // Velocity = new Vector2(-Velocity.X, Velocity.Y);
                    Velocity = new Vector2(Velocity.X - (float)1.0, Velocity.Y).Normalized();
                }
                else if (deltaX <= 35)
                {
                    // maybe like a 15 degree difference
                    Velocity = new Vector2(Velocity.X - (float)0.5, Velocity.Y).Normalized();
                }
                else if (deltaX >= 65 && deltaX <= 85)
                {
                    // maybe like a 15 degree difference
                    Velocity = new Vector2(Velocity.X + (float)0.5, Velocity.Y).Normalized();

                }
                else if (deltaX > 85)
                {
                    Velocity = new Vector2(Velocity.X + (float)1.0, Velocity.Y).Normalized();
                }

                // Emergency check in case the vertical velocity is near 0
                if (Math.Abs(Velocity.Y) <= 0.1)
                {
                    Velocity = new Vector2(Velocity.X, Velocity.Y - (float)0.25).Normalized();
                }
            }
        }

        // Check if the ball is below the floor
        if (Position.Y >= GameConstants.GAME_HEIGHT) {
            EmitSignal(SignalName.BallOffScreen);
        }
    }

    public void Pause()
    {
        _isPaused = true;
    }

    public void Resume()
    {
        _isPaused = false;
    }
}
