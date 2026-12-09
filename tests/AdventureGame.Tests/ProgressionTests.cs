using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

public sealed class ProgressionTests
{
	[Fact]
	public void BaselineAdventureUnlocksDoorsUsesLeverHealsDefeatsGoblinAndWins()
	{
		Game game = new();
		game.ProcessCommand("GO EAST");
		game.ProcessCommand("TAKE LAMP");
		game.ProcessCommand("USE LAMP");
		game.ProcessCommand("OPEN OAK DOOR");
		game.ProcessCommand("GO NORTH");
		game.ProcessCommand("TAKE IRON KEY");
		game.ProcessCommand("GO SOUTH");
		Assert.Contains("locked", game.ProcessCommand("GO EAST"), StringComparison.OrdinalIgnoreCase);
		game.ProcessCommand("OPEN IRON DOOR");
		game.ProcessCommand("GO EAST");
		game.ProcessCommand("TAKE WEAPON");
		Assert.Contains("no exit", game.ProcessCommand("GO NORTH"), StringComparison.OrdinalIgnoreCase);
		game.ProcessCommand("INTERACT LEVER");
		Assert.Contains("already open", game.ProcessCommand("INTERACT LEVER"), StringComparison.OrdinalIgnoreCase);
		game.ProcessCommand("GO NORTH");

		Assert.Equal("Workshop", game.Player.CurrentRoom.Name);
		game.ProcessCommand("TAKE POTION");
		Assert.Contains("not needed", game.ProcessCommand("USE POTION"), StringComparison.OrdinalIgnoreCase);
		Assert.Contains("wounds", game.ProcessCommand("GO EAST"), StringComparison.OrdinalIgnoreCase);
		Assert.Equal(HealthState.Wounded, game.Player.Health);
		Assert.Contains("healthy", game.ProcessCommand("USE POTION"), StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain(game.Player.Inventory, item => item.Name == "Potion");
		Assert.Contains("defeat", game.ProcessCommand("USE WEAPON ON GOBLIN"), StringComparison.OrdinalIgnoreCase);
		Assert.Empty(game.Player.CurrentRoom.Goblins);
		Assert.Contains("Inner Hall", game.ProcessCommand("GO EAST"));

		Assert.Contains("locked", game.ProcessCommand("OPEN TREASURE CHEST"), StringComparison.OrdinalIgnoreCase);
		Assert.Contains("no TREASURE", game.ProcessCommand("TAKE TREASURE"), StringComparison.OrdinalIgnoreCase);
		game.ProcessCommand("TAKE CHEST KEY");
		string opened = game.ProcessCommand("OPEN TREASURE CHEST");
		Assert.Contains("Treasure is now", opened);
		Assert.False(game.IsOver);
		Assert.Same(game.Treasure, game.Player.CurrentRoom.FindItem("Treasure"));
		Assert.Contains("already open", game.ProcessCommand("OPEN TREASURE CHEST"), StringComparison.OrdinalIgnoreCase);
		Assert.Single(game.Player.CurrentRoom.Items, item => ReferenceEquals(item, game.Treasure));
		Assert.Contains(game.TreasureChest.RequiredKey, game.Player.Inventory);

		string victory = game.ProcessCommand("TAKE TREASURE");
		Assert.Contains("Victory", victory);
		Assert.True(game.IsOver);
		Assert.True(game.Player.Carries(game.Treasure));
	}

	[Fact]
	public void OpeningTheChestDoesNotWinUntilTreasureIsTaken()
	{
		Game game = new();
		ReachInnerHall(game);
		game.ProcessCommand("TAKE CHEST KEY");

		Assert.Contains("Treasure is now", game.ProcessCommand("OPEN TREASURE CHEST"));
		Assert.False(game.IsOver);
		Assert.Contains("leave the dungeon", game.ProcessCommand("QUIT"));
		Assert.DoesNotContain("Victory", game.ProcessCommand("QUIT"));
		Assert.True(game.IsOver);
	}

	[Fact]
	public void SecondGoblinAttackEndsTheGame()
	{
		Game game = new();
		ReachWorkshop(game);

		Assert.Contains("wounds", game.ProcessCommand("GO EAST"), StringComparison.OrdinalIgnoreCase);
		Assert.Equal(HealthState.Wounded, game.Player.Health);
		Assert.Contains("defeated", game.ProcessCommand("GO EAST"), StringComparison.OrdinalIgnoreCase);
		Assert.True(game.Player.IsDefeated);
		Assert.True(game.IsOver);
	}

	private static void ReachInnerHall(Game game)
	{
		string[] commands =
		{
			"GO EAST", "TAKE LAMP", "USE LAMP", "OPEN OAK DOOR", "GO NORTH",
			"TAKE IRON KEY", "GO SOUTH", "OPEN IRON DOOR", "GO EAST", "TAKE WEAPON",
			"INTERACT LEVER", "GO NORTH", "TAKE POTION", "GO EAST", "USE POTION",
			"USE WEAPON ON GOBLIN", "GO EAST"
		};
		foreach (string command in commands)
		{
			game.ProcessCommand(command);
		}
	}

	private static void ReachWorkshop(Game game)
	{
		string[] commands =
		{
			"GO EAST", "TAKE LAMP", "USE LAMP", "OPEN OAK DOOR", "GO NORTH",
			"TAKE IRON KEY", "GO SOUTH", "OPEN IRON DOOR", "GO EAST",
			"INTERACT LEVER", "GO NORTH"
		};
		foreach (string command in commands)
		{
			game.ProcessCommand(command);
		}
	}
}
