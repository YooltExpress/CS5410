using Godot;

public partial class GameCamera : Camera2D
{
    [Export] Bird bird;
    [Export] float xOffset = 200f;
    
    private float _fixedY;

    public override void _Ready()
    {
        _fixedY = GlobalPosition.Y;
    }

    public override void _Process(double delta)
    {
        if (bird != null && !bird.HasCrashed)
        {
            GlobalPosition = new Vector2(bird.GlobalPosition.X + xOffset, _fixedY);
        }
    }
}