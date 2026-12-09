namespace AdventureGame;

public sealed class InteractCommand : ICommand
{
	public string Verb => "INTERACT";
	public bool HasValidArguments(IReadOnlyList<string> arguments) => arguments.Count > 0;

	public CommandResult Execute(Game game, IReadOnlyList<string> arguments)
	{
		string target = string.Join(" ", arguments);
		IInteractable? interactable = game.Player.CurrentRoom.FindInteractable(target);
		if (interactable is null)
		{
			return new CommandResult($"There is no interactable {target} here.");
		}

		interactable.TryInteract(game.Player, out string message);
		return new CommandResult(message);
	}
}
