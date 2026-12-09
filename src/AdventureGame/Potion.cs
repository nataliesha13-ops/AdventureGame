namespace AdventureGame;

public sealed class Potion : Item
{
	public Potion(string name, string description) : base(name, description)
	{
	}

	public override bool TryUse(Player player, string? targetName, out string message)
	{
		ArgumentNullException.ThrowIfNull(player);
		if (!player.Carries(this))
		{
			message = $"You are not carrying {Name}.";
			return false;
		}

		if (!string.IsNullOrWhiteSpace(targetName))
		{
			message = $"{Name} does not accept a target.";
			return false;
		}

		if (player.Health != HealthState.Wounded)
		{
			message = $"You are healthy; the {Name} is not needed.";
			return false;
		}

		player.Heal();
		player.TryRemoveItem(this);
		message = $"You drink the {Name} and feel healthy again.";
		return true;
	}
}
