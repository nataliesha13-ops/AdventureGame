namespace AdventureGame;

public abstract class Item
{
	public string Name { get; }
	public string Description { get; }

	protected Item(string name, string description)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		ArgumentException.ThrowIfNullOrWhiteSpace(description);
		Name = name;
		Description = description;
	}

	public virtual bool TryUse(Player player, string? targetName, out string message)
	{
		message = $"{Name} cannot be used that way.";
		return false;
	}
}
