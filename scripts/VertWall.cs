using Godot;
using System;
#nullable enable

public partial class VertWall : Area2D
{
	public event Action<int>? OnScore;
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
 	}


	public void OnBodyEntered(Node2D body)
	{
		GD.Print("True");
		if (body is Ball)
		{
			GD.Print("HELLO");
			OnScore?.Invoke(Name == "left" ? 2:1);
		}
	}	
}
