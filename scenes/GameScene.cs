using Godot;
using System;

// Current state of the game
public enum GameState
{
    NotStarted, // In between rounds
    Playing, // Currently active
    Paused
}

public partial class GameScene : Node2D
{
    // Signal for the end of the game
    [Signal]
    public delegate void GameOverEventHandler(int score);

    private const float BRICKS_OFFSET = 100;

    // Offset from the bricks to the ball
    private const float BALL_OFFSET = 50;

    // Speed multiplier for a brick per upgrade
    private const float BRICK_SPEED_MULTI = 1.2F;

    // Layers of bricks to display, from top to bottom.
    [Export]
    public Godot.Collections.Array<PackedScene> BrickLayers;

    [Export]
    public PackedScene BallScene;

    private GameState _state = GameState.NotStarted;

    private Ball _ball;

    private Label _scoreLabel;

    private int _score;

    // Current tier of brick speed boost
    private int _brickSpeedBoost;

    public override void _Ready()
    {
        for (int i = 0; i < BrickLayers.Count; i++)
        {
            float yValue = BRICKS_OFFSET + i * Brick.BRICK_HEIGHT;

            var brickScene = BrickLayers[i];

            for (float x = 0; x < GameConstants.GAME_WIDTH; x += Brick.BRICK_WIDTH)
            {
                var brick = brickScene.Instantiate<Brick>();
                brick.Position = new Vector2(x, yValue);
                brick.BrickHit += OnBrickHit;
                AddChild(brick);
            }
        }

        SetUpBall();

        // Set up node references
        _scoreLabel = GetNode<Label>("%GameScoreLabel");
    }

    // Sets up the ball
    private void SetUpBall()
    {
        _ball = BallScene.Instantiate<Ball>();

        _ball.Position = new Vector2(
            (GameConstants.GAME_WIDTH - Ball.BALL_SIZE) / 2,
            BRICKS_OFFSET + Brick.BRICK_HEIGHT * BrickLayers.Count + BALL_OFFSET
        );

        _ball.Pause();

        _ball.BallOffScreen += OnBallOffScreen;

        AddChild(_ball);
    }

    public void OnStartTimerTimeout()
    {
        _ball.Resume();
        _state = GameState.Playing;
    }

    private void OnBrickHit(int score, int speedBoost)
    {
        _score += score;
        _scoreLabel.Text = $"Score: {_score}";

        // Only apply the speed boost if that boost hasn't been reached yet.
        if (speedBoost > _brickSpeedBoost)
        {
            _brickSpeedBoost = speedBoost;

            // Speed up ball once you hit bricks further in
            _ball.SpeedMultiplier = (float)Math.Pow(BRICK_SPEED_MULTI, _brickSpeedBoost);
        }
    }

    private void OnBallOffScreen()
    {
        EmitSignal(SignalName.GameOver, _score);
    }
}
