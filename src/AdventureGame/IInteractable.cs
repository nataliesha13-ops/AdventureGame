namespace AdventureGame;

public interface IInteractable
{
	string Name { get; }
	bool TryInteract(Player player, out string message);
}
