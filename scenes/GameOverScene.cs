using Godot;
using System;

public partial class GameOverScene : Node2D
{
    private int _score = 0;

    private Label _scoreLabel;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("%GameOverScoreLabel");
    }

    public void SetScore(int score) {
        _score = score;
        _scoreLabel.Text = $"Score: {_score}";
    }
}
