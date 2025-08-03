using Godot;
using System;

public partial class Paddle : CharacterBody2D
{
    private const float SPEED = 500;
    private const float PADDLE_WIDTH = 100;

    private bool _isPaused;

    public override void _Process(double delta)
    {
        if (_isPaused) return;

        if (Input.IsActionPressed("Left"))
        {
            Velocity = SPEED * Vector2.Left;
        }
        else if (Input.IsActionPressed("Right"))
        {
            Velocity = SPEED * Vector2.Right;
        }
        else
        {
            Velocity = Vector2.Zero;
        }

        Position += Velocity * (float)delta;

        // Collide with sides
        if (Position.X < 0)
        {
            Position = new Vector2(0, Position.Y);
        }
        else if (Position.X > GameConstants.GAME_WIDTH - PADDLE_WIDTH)
        {
            Position = new Vector2(GameConstants.GAME_WIDTH - PADDLE_WIDTH, Position.Y);
        }
    }

    public void Pause() {
        _isPaused = true;
    }

    public void Resume() {
        _isPaused = false;
    }
}
