using Godot;
using System;

public partial class GameRestart : CanvasLayer
{
	[Export] public Control startContainer;

    public override void _Ready()
    {
        startContainer.Show();
        GetTree().Paused = true;
    }

    public void OnStartButtonPressed()
    {
        startContainer.Hide();
        GetTree().Paused = false;
        
        GD.Print("Game Started!");
    }
}
