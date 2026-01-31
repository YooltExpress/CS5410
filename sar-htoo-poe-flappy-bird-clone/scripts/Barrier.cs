using Godot;

public partial class Barrier : Node2D
{
    [Export] NinePatchRect bottomSprite; 
    [Export] float groundHeight = 525f;

	public override void _Ready()
	{
		TopLevel = true;
		CallDeferred(nameof(SyncToGround));
		var scoreArea = GetNode<Area2D>("ScoreArea");
    	scoreArea.BodyEntered += OnScoreAreaBodyEntered;
	}

	private void SyncToGround()
	{
		if (bottomSprite == null) return;

		float distance = 525f - bottomSprite.GlobalPosition.Y;

		if (distance > 0)
		{
			bottomSprite.Size = new Vector2(bottomSprite.Size.X, distance);
			
			var col = bottomSprite.GetParent().GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
			if (col != null && col.Shape is RectangleShape2D rect)
			{
				// Update the unique shape
				rect.Size = bottomSprite.Size;
				col.Position = bottomSprite.Position + (bottomSprite.Size / 2);
			}
		}
	}
	private void OnScoreAreaBodyEntered(Node2D body)
	{
		if (body is Bird)
		{
			GameManager.Instance.AddScore();
			GetNode<CollisionShape2D>("ScoreArea/CollisionShape2D").SetDeferred("disabled", true);
		}
	}
}