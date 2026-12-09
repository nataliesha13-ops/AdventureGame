using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

public sealed class DarknessTests
{
	[Fact]
	public void DarkRoomHazardPrecedesValidActionsButAllowsLampAndRetreat()
	{
		Game game = new();
		EnterArchive(game, carryLamp: true);

		Assert.Contains("switch on", game.ProcessCommand("USE LAMP"), StringComparison.OrdinalIgnoreCase);
		Assert.Contains("Archive:", game.ProcessCommand("LOOK"));

		game.ProcessCommand("USE LAMP");
		Assert.Contains("switch on", game.ProcessCommand("USE LAMP"), StringComparison.OrdinalIgnoreCase);
		game.ProcessCommand("USE LAMP");
		Assert.Contains("Grue", game.ProcessCommand("INVENTORY"));
		Assert.True(game.Player.IsDefeated);
		Assert.True(game.IsOver);
	}

	[Fact]
	public void InvalidCommandsAndActualEntryExitAreSafeInDarkness()
	{
		Game game = new();
		EnterArchive(game, carryLamp: true);

		Assert.Contains("Unknown", game.ProcessCommand("FLY NORTH"));
		Assert.Contains("Invalid", game.ProcessCommand("LOOK EXTRA"));
		Assert.Contains("move SOUTH", game.ProcessCommand("GO SOUTH"));
		Assert.False(game.Player.IsDefeated);
		Assert.Equal("Gallery", game.Player.CurrentRoom.Name);
	}

	[Fact]
	public void ActiveDroppedLampIlluminatesItsRoomAndCanBeRecovered()
	{
		Game game = new();
		EnterArchive(game, carryLamp: true);
		game.ProcessCommand("USE LAMP");
		Lamp lamp = Assert.IsType<Lamp>(Assert.Single(game.Player.Inventory));

		game.ProcessCommand("DROP LAMP");

		Assert.True(Program.HasLight(game.Player));
		Assert.Contains("Archive:", game.ProcessCommand("LOOK"));
		Assert.Contains("not carrying", game.ProcessCommand("USE LAMP"), StringComparison.OrdinalIgnoreCase);
		Assert.False(game.Player.IsDefeated);
		game.ProcessCommand("TAKE LAMP");
		Assert.True(lamp.IsOn);
		Assert.Same(lamp, Assert.Single(game.Player.Inventory));
	}

	[Fact]
	public void UnavailableWellFormedActionInDarknessTriggersGrueBeforeNormalFailure()
	{
		Game game = new();
		EnterArchive(game, carryLamp: false);

		string result = game.ProcessCommand("GO UP");
		Assert.Contains("Grue", result);
		Assert.DoesNotContain("There is no exit UP", result);
		Assert.True(game.Player.IsDefeated);
		Assert.Same(game.Rooms.Single(room => room.Name == "Archive"), game.Player.CurrentRoom);
	}

	[Fact]
	public void LampInAnotherRoomDoesNotIlluminateTheDarkRoom()
	{
		Game game = new();
		game.ProcessCommand("GO EAST");
		game.ProcessCommand("TAKE LAMP");
		game.ProcessCommand("USE LAMP");
		game.ProcessCommand("DROP LAMP");
		game.ProcessCommand("OPEN OAK DOOR");

		Assert.Contains("dark", game.ProcessCommand("GO NORTH"), StringComparison.OrdinalIgnoreCase);
		Assert.False(Program.HasLight(game.Player));
		Assert.Contains("Grue", game.ProcessCommand("TAKE BRASS TOKEN"));
	}

	[Fact]
	public void QuitIsSafeInDarknessAndMalformedUseDoesNotTriggerTheGrue()
	{
		Game game = new();
		EnterArchive(game, carryLamp: false);

		Assert.Contains("Invalid", game.ProcessCommand("USE LAMP ON TARGET ON EXTRA"));
		Assert.False(game.Player.IsDefeated);
		Assert.Contains("leave the dungeon", game.ProcessCommand("QUIT"));
		Assert.False(game.Player.IsDefeated);
		Assert.True(game.IsOver);
	}

	private static void EnterArchive(Game game, bool carryLamp)
	{
		game.ProcessCommand("GO EAST");
		if (carryLamp)
		{
			game.ProcessCommand("TAKE LAMP");
		}

		game.ProcessCommand("OPEN OAK DOOR");
		game.ProcessCommand("GO NORTH");
	}
}
