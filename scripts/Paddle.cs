using Godot;
using System;
using System.Threading.Tasks;
#nullable enable

public partial class Paddle : CharacterBody2D
{
	[Export] public int PlayerID = 1;
	[Export] public Vector2 Size = new Vector2(16, 90);
	[Export] public float Speed = 420f;
	private int initX;

	public override void _Ready()
	{
		initX = (PlayerID == 1) ? 15 : 625;
	}
	public override void _PhysicsProcess(double delta)
	{
		float inputDir = Input.GetActionStrength($"player{PlayerID}_down") - Input.GetActionStrength($"player{PlayerID}_up");
		
		Velocity = new Vector2(0, inputDir * Speed);
		MoveAndSlide();

		float halfHeight = Size.Y/2.0f;
		Position = new Vector2(initX, Mathf.Clamp(Position.Y, halfHeight, 360-halfHeight));
	}
}
