using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

public sealed class CoreTests
{
	[Fact]
	public void MovementUsesReciprocalRoomConnections()
	{
		Game game = new();

		Assert.Contains("Gallery", game.ProcessCommand("GO EAST"));
		Assert.Equal("Gallery", game.Player.CurrentRoom.Name);
		Assert.Contains("Entrance", game.Player.CurrentRoom.WestRoom?.Name);
	}

	[Fact]
	public void TakingAndDroppingMoveTheSameItemReference()
	{
		Game game = new();
		game.ProcessCommand("GO EAST");
		Item item = game.Player.CurrentRoom.FindItem("old coin")!;

		Assert.Contains("take", game.ProcessCommand("TAKE OLD COIN"), StringComparison.OrdinalIgnoreCase);
		Assert.Same(item, Assert.Single(game.Player.Inventory));
		Assert.Null(game.Player.CurrentRoom.FindItem("Old Coin"));

		game.ProcessCommand("DROP OLD COIN");

		Assert.Same(item, game.Player.CurrentRoom.FindItem("Old Coin"));
		Assert.Empty(game.Player.Inventory);
	}

	[Fact]
	public void UnknownAndMalformedCommandsAreRejectedWithoutMovement()
	{
		Game game = new();

		Assert.Contains("Unknown", game.ProcessCommand("FLY NORTH"));
		Assert.Contains("Invalid", game.ProcessCommand("GO"));
		Assert.Same(game.Entrance, game.Player.CurrentRoom);
	}
}
