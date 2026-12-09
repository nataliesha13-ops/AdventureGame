namespace AdventureGame;

public sealed class Weapon : Item
{
	public Weapon(string name, string description) : base(name, description)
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

		if (string.IsNullOrWhiteSpace(targetName))
		{
			message = $"Specify a target for the {Name}.";
			return false;
		}

		Creature? target = player.CurrentRoom.FindCreature(targetName);
		if (target is not Goblin goblin)
		{
			message = $"There is no {targetName} here for the {Name} to defeat.";
			return false;
		}

		player.CurrentRoom.RemoveCreature(goblin);
		message = $"You defeat the {goblin.Name} with the {Name}.";
		return true;
	}
}
