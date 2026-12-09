namespace AdventureGame;

public sealed class OpenCommand : ICommand
{
	public string Verb => "OPEN";
	public bool HasValidArguments(IReadOnlyList<string> arguments) => arguments.Count > 0;

	public CommandResult Execute(Game game, IReadOnlyList<string> arguments)
	{
		string target = string.Join(" ", arguments);
		IOpenable? openable = game.Player.CurrentRoom.FindOpenable(target);
		if (openable is null)
		{
			return new CommandResult($"There is no openable {target} here.");
		}

		openable.TryOpen(game.Player, out string message);
		return new CommandResult(message);
	}
}
