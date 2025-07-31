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
    private Node2D CurrentScene { get; set; }

    public override void _Ready()
    {
        SetUpTitleScreen();
    }

    // Set up the title screen
    private void SetUpTitleScreen()
    {
        if (CurrentScene != null)
        {
            RemoveChild(CurrentScene);
        }

        var titleScene = TitleScreenScene.Instantiate<TitleScreen>();

        // Set up listener for the game start
        titleScene.StartGame += OnStartGame;

        CurrentScene = titleScene;

        AddChild(CurrentScene);
    }

    private void OnStartGame()
    {
        // Start the game
        RemoveChild(CurrentScene);

        var gameScene = GameScene.Instantiate<GameScene>();

        CurrentScene = gameScene;

        AddChild(CurrentScene);
    }
}
