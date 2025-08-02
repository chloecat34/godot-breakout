using Godot;
using System;

public partial class MainScene : Node2D
{
    // Scene for the TitleScreen
    [Export]
    public PackedScene TitleScreenScene;

    // Scene for the GameScene
    [Export]
    public PackedScene GameScene;

    [Export]
    public PackedScene GameOverScene;

    // Current loaded scene (can be null if no scene is loaded)
    private Node2D _currentScene;

    public override void _Ready()
    {
        SetUpTitleScreen();
    }

    // Set up the title screen
    private void SetUpTitleScreen()
    {
        if (_currentScene != null)
        {
            RemoveChild(_currentScene);
        }

        var titleScene = TitleScreenScene.Instantiate<TitleScreen>();

        // Set up listener for the game start
        titleScene.StartGame += OnStartGame;

        _currentScene = titleScene;

        AddChild(_currentScene);
    }

    private void OnStartGame()
    {
        // Start the game
        RemoveChild(_currentScene);

        var gameScene = GameScene.Instantiate<GameScene>();
        gameScene.GameOver += OnGameOver;

        _currentScene = gameScene;

        AddChild(_currentScene);
    }

    private void OnGameOver(int score)
    {
        // Go to the game over screen
        RemoveChild(_currentScene);

        var gameOverScene = GameOverScene.Instantiate<GameOverScene>();
        gameOverScene.RestartGame += OnStartGame;
        _currentScene = gameOverScene;

        AddChild(_currentScene);

        // Set the score (this needs to be done after adding it to the main scene so that _Ready can be called to get the label)
        gameOverScene.SetScore(score);
    }
}
