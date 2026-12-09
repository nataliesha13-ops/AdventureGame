namespace AdventureGame;

public sealed class Door : IOpenable
{
	public string Name { get; }
	public Item? RequiredKey { get; }
	public bool IsLocked { get; private set; }
	public bool IsOpen { get; private set; }

	public Door(string name, Item? requiredKey = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		Name = name;
		RequiredKey = requiredKey;
		IsLocked = requiredKey is not null;
	}

	public bool TryOpen(Player player, out string message)
	{
		ArgumentNullException.ThrowIfNull(player);
		if (IsOpen)
		{
			message = $"{Name} is already open.";
			return false;
		}

		if (IsLocked && (RequiredKey is null || !player.Carries(RequiredKey)))
		{
			message = $"{Name} is locked. You need its key.";
			return false;
		}

		IsLocked = false;
		IsOpen = true;
		message = $"You unlock and open the {Name}.";
		return true;
	}

	public string StateDescription => IsLocked ? "locked" : IsOpen ? "open" : "closed";
}
