using Godot;
using System;

public partial class GameScene : Node2D
{
    private const float BRICKS_OFFSET = 100;

    // Layers of bricks to display, from top to bottom.
    [Export]
    public Godot.Collections.Array<PackedScene> BrickLayers { get; set; }

    public override void _Ready()
    {
        for (int i = 0; i < BrickLayers.Count; i++)
        {
            float yValue = 100 + i * Brick.BRICK_HEIGHT;

            var brickScene = BrickLayers[i];

            for (float x = 0; x < GameConstants.GAME_WIDTH; x += Brick.BRICK_WIDTH)
            {
                var brick = brickScene.Instantiate<Node2D>();
                brick.Position = new Vector2(x, yValue);
                AddChild(brick);
            }
        }
    }
}
