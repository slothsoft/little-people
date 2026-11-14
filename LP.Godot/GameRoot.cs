using Godot;
using System;
using LP.GameModes.Classic;

public partial class GameRoot : Node
{
	private ClassicGame? _game;

	public override void _Ready()
	{
		_game = new ClassicGame();
		GD.Print("ClassicGame initialisiert");
	}
}
