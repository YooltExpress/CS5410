using Godot;
using System;

public partial class GameOverUi : CanvasLayer
{
	[Export] Control _container;
	[Export] Label currentScoreLabel;
	[Export] Label highScoreLabel;
	[Export] Label scoreLabel;

    public override void _Ready()
    {
		GD.Print("GameOverUI is ready. Connecting to Bird's BirdCrashed signal.");
        _container = GetNode<Control>("Container");
        _container.Hide(); // Hide the UI when the game starts
		CallDeferred(nameof(ConnectToBird));
    }

	private void ConnectToBird()
	{
		if (GameManager.Instance != null && GameManager.Instance.bird != null)
		{
			GameManager.Instance.bird.BirdCrashed += OnBirdCrashed;
			GD.Print("GameOverUI: Successfully connected to Bird signal!");
		}
		else
		{
			GD.PrintErr("GameOverUI: Could not find Bird! Check GameManager Inspector.");
		}
	}
    private void OnBirdCrashed()
    {
		if (GameManager.Instance != null)
		{
			int currentScore = GameManager.Instance.ScoreLabel.Text != null ? int.Parse(GameManager.Instance.ScoreLabel.Text.Split(' ')[1]) : 0;
			scoreLabel.Visible = false;
			currentScoreLabel.Text = "Score: " + currentScore.ToString();
			highScoreLabel.Text = "High Score: " + GameManager.Instance.GetHighScore().ToString();
		}
		_container.Show();
		GD.Print("Game Over! Bird has crashed.");
    }

    public void OnRestartButtonPressed()
    {
        GetTree().ReloadCurrentScene();
    }
}