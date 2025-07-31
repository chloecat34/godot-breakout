using Godot;
using System;

public partial class MainScene : Node2D
{
	// Scene for the TitleScreen
	[Export]
	public PackedScene TitleScreenScene;

	// Current loaded scene
	private Node2D CurrentScene;

	public override void _Ready()
	{
		CurrentScene = TitleScreenScene.Instantiate<Node2D>();
        AddChild(CurrentScene);
    }
}
