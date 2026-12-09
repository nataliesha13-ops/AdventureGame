namespace AdventureGame;

public sealed class Lamp : Item
{
	public bool IsOn { get; private set; }

	public Lamp(string name, string description) : base(name, description)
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

		message = Toggle(player);
		return true;
	}

	public string Toggle(Player player)
	{
		ArgumentNullException.ThrowIfNull(player);
		IsOn = !IsOn;
		string message = IsOn
			? $"You switch on the {Name}."
			: $"You switch off the {Name}.";
		if (!IsOn && player.CurrentRoom.IsDark && !Program.HasLight(player))
		{
			message += $"{Environment.NewLine}The room falls dark.";
		}

		return message;
	}
}
