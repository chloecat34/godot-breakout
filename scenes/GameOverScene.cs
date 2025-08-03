using Godot;
using System;

public partial class GameOverScene : Node2D
{
    [Signal]
    public delegate void RestartGameEventHandler();

    private int _score = 0;

    private Label _scoreLabel, _highscoreLabel;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("%GameOverScoreLabel");
        _highscoreLabel = GetNode<Label>("%HighScoreLabel");
    }

    public void SetScore(int score)
    {
        _score = score;
        _scoreLabel.Text = $"Score: {_score}";

        // Check the highscore
        int highscore = HighscoreTracker.GetHighscore();

        if (score > highscore)
        {
            _highscoreLabel.Text = $"New highscore!";
            HighscoreTracker.SetHighscore(score);
        }
        else
        {
            _highscoreLabel.Text = $"Highscore: {highscore}";
        }
    }

    private void OnRestartButtonPressed()
    {
        EmitSignal(SignalName.RestartGame);
    }
}
