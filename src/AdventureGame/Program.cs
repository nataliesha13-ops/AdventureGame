namespace AdventureGame;

public static class Program
{
	private static void Main() => new Game().Run(Console.In, Console.Out);

	public static bool HasLight(Player player)
	{
		ArgumentNullException.ThrowIfNull(player);
		return player.Inventory.OfType<Lamp>().Any(lamp => lamp.IsOn) ||
			player.CurrentRoom.Items.OfType<Lamp>().Any(lamp => lamp.IsOn);
	}

	public static void ShowRoom(Player player) =>
		Console.WriteLine(Game.DescribeRoom(player));
}
