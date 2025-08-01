using Godot;
using System;

public partial class Brick : StaticBody2D
{

    // Signal for the brick being hit
    [Signal]
    public delegate void BrickHitEventHandler(int score);

    public const float BRICK_WIDTH = 60;
    public const float BRICK_HEIGHT = 20;

    // Score gotten from breaking a brick
    [Export]
    public int Score = 0;

    // Color for the brick
    [Export]
    public Color Color;

    public override void _Ready()
    {
        GetNode<ColorRect>("ColorRect").Color = Color;
    }

    // Runs when the brick is hit
    public void OnHit()
    {
        EmitSignal(SignalName.BrickHit, Score);

        QueueFree();
    }
}
