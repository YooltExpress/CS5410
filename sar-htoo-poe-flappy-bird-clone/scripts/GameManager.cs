using Godot;
using System;
using System.IO;

public partial class GameManager : Node
{
	public static GameManager Instance;

	[Export] PackedScene barrierScene;
	[Export] float barrierSpawnInterval = 550f;
	[Export] Vector2 spawnHeightRange = new Vector2(150f, 375f);
	[Export] public Bird bird;
	[Export] public AudioStreamPlayer scoreSound;
	[Export] public Label ScoreLabel;
	
	private float lastPlayersX = 0f;
	private float distanceTravelled = 0f;
	private int score = 0;
	private int highScore = 0;
	private string savePath = "user://highscore.cfg";
	public override void _Ready()
	{
		Instance = this;
		LoadHighScore();
		UpdateScoreLabel();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (bird.HasCrashed || bird == null) return;
		float deltaX = bird.Position.X - lastPlayersX;
		lastPlayersX = bird.Position.X;

		distanceTravelled += deltaX;

		if (distanceTravelled >= barrierSpawnInterval)
		{
			distanceTravelled = 0f;

			Node2D barrier = barrierScene.Instantiate<Node2D>();
			AddChild(barrier);

			float yPos = (float)GD.RandRange(spawnHeightRange.X, spawnHeightRange.Y);
			float screenWidth = GetViewport().GetVisibleRect().Size.X;
			barrier.Position = new Vector2(bird.Position.X + (screenWidth ) + 100, yPos);
		}
	}
	public void AddScore()
	{
		score++;
		GD.Print("Score: " + score);
		if (scoreSound != null) 
		{
			GD.Print("GameManager: Playing score sound.");
			scoreSound.Play();
		}
		else 
		{
			GD.PrintErr("GameManager Error: scoreSound is NOT assigned in the Inspector!");
		}
		UpdateScoreLabel();
		if (score > highScore)
		{
			highScore = score;
			SaveHighScore();
		}
	}
	private void SaveHighScore()
	{
		var config = new ConfigFile();
		config.SetValue("Scores", "HighScore", highScore);
		config.Save(savePath);
	}
	private void LoadHighScore()
	{
		var config = new ConfigFile();
		Error err = config.Load(savePath);
		if (err == Error.Ok)
		{
			highScore = (int)config.GetValue("Scores", "HighScore", 0);
		}
	}	

	public int GetHighScore() => highScore;
	
	private void UpdateScoreLabel()
	{
		ScoreLabel.Text = "Score: " + score.ToString();
	}

}
