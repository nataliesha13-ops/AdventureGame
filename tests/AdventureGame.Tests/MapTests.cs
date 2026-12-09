using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

public sealed class MapTests
{
	[Fact]
	public void MapListsTheDungeonAndItsPassageStates()
	{
		Game game = new();

		string map = game.ProcessCommand("MAP");

		Assert.Contains("Entrance", map);
		Assert.Contains("Iron Door locked", map);
		Assert.Contains("Workshop", map);
		Assert.Contains("Inner Hall", map);
	}
}
