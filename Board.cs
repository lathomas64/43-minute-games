using Godot;
using System;

public partial class Board : VBoxContainer
{
	[Export]
	public int ranks;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("foo");
		for (int i = 0; i < ranks; i++)
		{
			GD.Print(i);
			ColorRect temp = new ColorRect();
			temp.Size = new Vector2(40, 40);
			this.AddChild(temp);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
