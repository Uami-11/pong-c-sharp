using Godot;
using System;
using System.Collections;

public partial class Ball : CharacterBody2D
{
	[Export] public float Speed = 300f;
	private Vector2 _velocity;
	private AudioStreamPlayer2D _hitSound;

	public override void _Ready()
	{
		_hitSound = GetNodeOrNull<AudioStreamPlayer2D>("HitSFX");
		Reset();
	}
	public void Reset()
	{
		Position = new Vector2(320, 180);
		var directions = new Godot.Collections.Array<int> {1, -1};
		var randx = directions.PickRandom();
		var randy = directions.PickRandom();
		Speed = 300f;
		_velocity = new Vector2(randx, randy) * Speed;
	}

	public override void _PhysicsProcess(double delta)
	{
		var collision = MoveAndCollide(_velocity * (float) delta);
		if (collision != null)
		{
			if (collision.GetCollider() is Paddle)
			{
				_velocity.X *= -1.1f;                     // reverse X + speed up
				_hitSound.Play();
			}
			else
			{
				_velocity.Y *= -1;                        // top/bottom walls
			}
		}
   }

}
