namespace AdventureGame;

public sealed class GoCommand : ICommand
{
	public string Verb => "GO";
	public bool HasValidArguments(IReadOnlyList<string> arguments) => arguments.Count == 1;

	public CommandResult Execute(Game game, IReadOnlyList<string> arguments)
	{
		bool moved = game.Player.TryMove(arguments[0], out string message);
		return new CommandResult(message, moved);
	}
}

public sealed class LookCommand : ICommand
{
	public string Verb => "LOOK";
	public bool HasValidArguments(IReadOnlyList<string> arguments) => arguments.Count == 0;
	public CommandResult Execute(Game game, IReadOnlyList<string> arguments) =>
		new(game.DescribeCurrentRoom());
}

public sealed class TakeCommand : ICommand
{
	public string Verb => "TAKE";
	public bool HasValidArguments(IReadOnlyList<string> arguments) => arguments.Count > 0;
	public CommandResult Execute(Game game, IReadOnlyList<string> arguments)
	{
		game.Player.TryTake(string.Join(" ", arguments), out string message);
		return new CommandResult(message);
	}
}

public sealed class DropCommand : ICommand
{
	public string Verb => "DROP";
	public bool HasValidArguments(IReadOnlyList<string> arguments) => arguments.Count > 0;
	public CommandResult Execute(Game game, IReadOnlyList<string> arguments)
	{
		game.Player.TryDrop(string.Join(" ", arguments), out string message);
		return new CommandResult(message);
	}
}

public sealed class InventoryCommand : ICommand
{
	public string Verb => "INVENTORY";
	public bool HasValidArguments(IReadOnlyList<string> arguments) => arguments.Count == 0;
	public CommandResult Execute(Game game, IReadOnlyList<string> arguments) =>
		new(game.DescribeInventory());
}

public sealed class UseCommand : ICommand
{
	public string Verb => "USE";

	public bool HasValidArguments(IReadOnlyList<string> arguments)
	{
		if (arguments.Count == 0)
		{
			return false;
		}

		int separator = -1;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (!string.Equals(arguments[index], "ON", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			if (separator >= 0 || index == 0 || index == arguments.Count - 1)
			{
				return false;
			}

			separator = index;
		}

		return separator != 0;
	}

	public CommandResult Execute(Game game, IReadOnlyList<string> arguments)
	{
		int separator = -1;
		for (int index = 0; index < arguments.Count; index++)
		{
			if (string.Equals(arguments[index], "ON", StringComparison.OrdinalIgnoreCase))
			{
				separator = index;
				break;
			}
		}

		string itemName = separator < 0
			? string.Join(" ", arguments)
			: string.Join(" ", arguments.Take(separator));
		string? targetName = separator < 0
			? null
			: string.Join(" ", arguments.Skip(separator + 1));
		Item? item = game.Player.Inventory.FirstOrDefault(
			carried => Room.NameMatches(carried.Name, itemName));
		if (item is null)
		{
			return new CommandResult($"You are not carrying {itemName}.");
		}

		item.TryUse(game.Player, targetName, out string message);
		return new CommandResult(message);
	}
}
