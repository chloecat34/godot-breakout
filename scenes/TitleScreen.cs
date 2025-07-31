using Godot;
using System;

public partial class TitleScreen : Node2D
{
    // Signal to start the game
    // It is a signal so that we don't need this part of the program to know about everything that listens to it.
    [Signal]
    public delegate void StartGameEventHandler();

    private void OnStartButtonPressed()
    {
        EmitSignal(SignalName.StartGame);
    }
}
