namespace AdventureGame;

public interface ICommand
{
	string Verb { get; }
	bool HasValidArguments(IReadOnlyList<string> arguments);
	CommandResult Execute(Game game, IReadOnlyList<string> arguments);
}

public sealed record CommandResult(string Message, bool ShowRoom = false);
