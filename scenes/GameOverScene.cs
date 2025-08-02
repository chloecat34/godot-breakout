using Godot;
using System;

public partial class GameOverScene : Node2D
{
    [Signal]
    public delegate void RestartGameEventHandler();

    private int _score = 0;

    private Label _scoreLabel;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("%GameOverScoreLabel");
    }

    public void SetScore(int score)
    {
        _score = score;
        _scoreLabel.Text = $"Score: {_score}";
    }

    private void OnRestartButtonPressed()
    {
        EmitSignal(SignalName.RestartGame);
    }
}
