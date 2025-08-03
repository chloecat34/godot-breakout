using Godot;
using System;

public partial class HighscoreTracker : Node
{
    private const string SAVE_PATH = "user://highscore.txt";

    private static int _highscore = 0;

    private static void LoadHighscore()
    {
        // Make sure the file exists
        if (!FileAccess.FileExists(SAVE_PATH))
            return;

        // Read the highscore from the file
        var highscoreFile = FileAccess.Open(SAVE_PATH, FileAccess.ModeFlags.Read);

        // File could not be opened
        if (highscoreFile == null)
            return;

        // Try to read the file
        var line = highscoreFile.GetLine();

        try
        {
            _highscore = int.Parse(line);
        }
        catch
        {
            return;
        }
    }

    public override void _Ready()
    {
        LoadHighscore();
    }

    public static int GetHighscore()
    {
        return _highscore;
    }

    public static void SetHighscore(int highscore)
    {
        _highscore = highscore;

        // Should just be able to overwrite the file
        var highscoreFile = FileAccess.Open(SAVE_PATH, FileAccess.ModeFlags.Write);

        highscoreFile.StoreLine(_highscore.ToString());
    }
}
