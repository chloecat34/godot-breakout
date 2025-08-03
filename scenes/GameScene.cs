using Godot;
using System;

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

    // Speed multiplier for each round
    private const float ROUND_SPEED_MULTI = 1.1F;

    // Points per completed round
    private const int ROUND_BONUS = 100;

    // Layers of bricks to display, from top to bottom.
    [Export]
    public Godot.Collections.Array<PackedScene> BrickLayers;

    [Export]
    public PackedScene BallScene;

    private Ball _ball;

    private Label _scoreLabel;

    private int _score;

    // Current tier of brick speed boost
    private int _brickSpeedBoost;

    // Track the number of bricks currently on the screen
    private int _brickCount;

    // Number of rounds completed
    private int _roundsCompleted = 0;

    private bool _isPaused = false;

    private Control _roundsDisplay;

    private Label _roundsLabel;

    private Paddle _paddle;

    private Timer _startTimer, _roundTimer;

    private Node2D _pauseScreen, _bricks;

    public override void _Ready()
    {
        // Set up node references
        _scoreLabel = GetNode<Label>("%GameScoreLabel");
        _roundsDisplay = GetNode<Control>("RoundsDisplay");
        _roundsLabel = GetNode<Label>("%RoundsDisplayLabel");
        _paddle = GetNode<Paddle>("Paddle");
        _startTimer = GetNode<Timer>("StartTimer");
        _roundTimer = GetNode<Timer>("RoundTimer");
        _pauseScreen = GetNode<Node2D>("PauseScreen");
        _bricks = GetNode<Node2D>("Bricks");

        SetUpGame();
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("Pause"))
        {
            if (_isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    // Sets up the game
    private void SetUpGame()
    {
        // Set up the bricks first
        _brickCount = 0;
        _brickSpeedBoost = 0;

        for (int i = 0; i < BrickLayers.Count; i++)
        {
            float yValue = BRICKS_OFFSET + i * Brick.BRICK_HEIGHT;

            var brickScene = BrickLayers[i];

            for (float x = 0; x < GameConstants.GAME_WIDTH; x += Brick.BRICK_WIDTH)
            {
                var brick = brickScene.Instantiate<Brick>();
                brick.Position = new Vector2(x, yValue);
                brick.BrickHit += OnBrickHit;
                _bricks.AddChild(brick);
                _brickCount++;
            }
        }

        SetUpBall();
    }

    // Sets up the ball
    private void SetUpBall()
    {
        _ball = BallScene.Instantiate<Ball>();

        _ball.Position = new Vector2(
            (GameConstants.GAME_WIDTH - Ball.BALL_SIZE) / 2,
            BRICKS_OFFSET + Brick.BRICK_HEIGHT * BrickLayers.Count + BALL_OFFSET
        );

        _ball.SpeedMultiplier = BallSpeedMultiplier();

        _ball.Pause();

        _ball.BallOffScreen += OnBallOffScreen;
        _ball.BallCollide += OnBallCollide;

        AddChild(_ball);
    }

    private void OnStartTimerTimeout()
    {
        _ball.Resume();
    }

    // Adds to the score
    private void AddScore(int score)
    {
        _score += score;
        _scoreLabel.Text = $"Score: {_score}";
    }

    // Gets the speed multiplier for the ball
    private float BallSpeedMultiplier()
    {
        return (float)Math.Pow(BRICK_SPEED_MULTI, _brickSpeedBoost) * (float)Math.Pow(ROUND_SPEED_MULTI, _roundsCompleted);
    }

    private void OnBrickHit(int score, int speedBoost)
    {
        AddScore(score);

        _brickCount--;

        // Only apply the speed boost if that boost hasn't been reached yet.
        if (speedBoost > _brickSpeedBoost)
        {
            _brickSpeedBoost = speedBoost;

            // Speed up ball once you hit bricks further in
            _ball.SpeedMultiplier = BallSpeedMultiplier();
        }

        // Check if we are out of bricks
        if (_brickCount == 0)
        {
            OnFinishRound();
        }
    }

    private void OnBallOffScreen()
    {
        EmitSignal(SignalName.GameOver, _score);
    }

    // Round is finished
    private void OnFinishRound()
    {
        _roundsCompleted++;
        RemoveChild(_ball);

        // Add the bonus for completing the round
        AddScore(ROUND_BONUS * _roundsCompleted);

        // Bonus sound effect
        GetNode<AudioStreamPlayer>("RoundClearSound").Play();

        // Make the rounds display visible
        _roundsLabel.Text = $"Round {_roundsCompleted} complete!";
        _roundsDisplay.Visible = true;

        // Start the timer for the next round
        _roundTimer.Start();
    }

    private void OnRoundTimerTimeout()
    {
        // Hide the rounds display
        _roundsDisplay.Visible = false;

        // Now start the next round
        SetUpGame();
        GetNode<Timer>("StartTimer").Start();
    }

    private void Pause()
    {
        _isPaused = true;
        _paddle.Pause();
        _startTimer.Paused = true;
        _roundTimer.Paused = true;
        _pauseScreen.Visible = true;

        if (_ball != null)
        {
            _ball.Visible = false;
            _ball.Pause();

        }
    }

    private void Resume()
    {
        _isPaused = false;
        _paddle.Resume();
        _startTimer.Paused = false;
        _roundTimer.Paused = false;
        _pauseScreen.Visible = false;

        if (_ball != null)
        {
            _ball.Visible = true;
            _ball.Resume();

        }
    }

    private void OnBallCollide()
    {
        GetNode<AudioStreamPlayer>("BeepSound").Play(0.05F);
    }
}
