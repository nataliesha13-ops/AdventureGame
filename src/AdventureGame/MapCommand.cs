namespace AdventureGame;

public sealed class MapCommand : ICommand
{
	public string Verb => "MAP";
	public bool HasValidArguments(IReadOnlyList<string> arguments) => arguments.Count == 0;
	public CommandResult Execute(Game game, IReadOnlyList<string> arguments) =>
		new(game.DescribeMap());
}
