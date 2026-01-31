using Godot;
using System;

public partial class Bird : RigidBody2D
{
	[Export] float speed = 200f;
	[Export] float jumpPower = 350f;
	[Export] float resetTimer = 1f;
	[Signal]public delegate void BirdCrashedEventHandler();
	[Export] public AudioStreamPlayer Flap;
	[Export] public AudioStreamPlayer Die;

	private Vector2 movementThisFrame = new Vector2();
	private Vector2 jumpImpulse = new Vector2();
	public bool HasCrashed = false;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		movementThisFrame.X = speed;
		jumpImpulse.Y = -jumpPower;
		LockRotation = true;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void _PhysicsProcess(double delta)
	{
		if (HasCrashed) return;
		Vector2 velocity = LinearVelocity;
		velocity.X = speed;
		LinearVelocity = velocity;
		if (LinearVelocity.Y > 0)
		{
			Rotation = Mathf.LerpAngle(Rotation, Mathf.DegToRad(90), (float)delta *5.0f);
		}

	}

	public override void _Input(InputEvent @event)
	{
		if (HasCrashed) return;
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
		{
			Jump();
		}
		else if (@event is InputEventKey keyEvent && keyEvent.Pressed && keyEvent.Keycode == Key.Space)
		{
			Jump();
		}
	}

	private void Jump() 
	{
		movementThisFrame.Y = 0f;
		LinearVelocity = movementThisFrame;

		ApplyImpulse(jumpImpulse);
		Rotation = Mathf.DegToRad(-45);
		if (Flap != null) 
		{
			Flap.Play(); 
			Flap.Seek(0);
		}

	}

	public void StopPlayer()
	{
		if (HasCrashed) return;
		HasCrashed = true;
		GD.Print("Bird: Crashed!");
		EmitSignal(SignalName.BirdCrashed);
		CollisionMask = 4; 

		LinearVelocity = new Vector2(0, -150f); 
		Freeze = false;
		GravityScale = 3.0f;
		Die.Play();
		
		LockRotation = false;
		AngularVelocity = 0f;
		
	}
	public void _on_body_entered(Node body)
	{
		if (body.IsInGroup("Ceiling"))
		{
			return; 
		}
		if (!HasCrashed)
		{
			StopPlayer();
		}
		else if (body is Ground)
		{
			SetDeferred(PropertyName.Freeze, true);
		}
	}

}
