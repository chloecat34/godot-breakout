using Godot;
using System;

public partial class Brick : StaticBody2D
{
    public const float BRICK_WIDTH = 40;
    public const float BRICK_HEIGHT = 15;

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
}
