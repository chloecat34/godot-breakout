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

        _currentScene = gameScene;

        AddChild(_currentScene);
    }
}
