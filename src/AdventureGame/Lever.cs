namespace AdventureGame;

public sealed class Lever : IInteractable
{
	private readonly Room _source;
	private readonly Room _destination;
	private readonly string _direction;

	public string Name { get; }
	public bool IsActivated { get; private set; }

	public Lever(string name, Room source, Room destination, string direction)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		_source = source ?? throw new ArgumentNullException(nameof(source));
		_destination = destination ?? throw new ArgumentNullException(nameof(destination));
		_direction = Room.NormalizeDirection(direction);
		if (_direction.Length == 0)
		{
			throw new ArgumentException("Use NORTH, SOUTH, EAST, or WEST.", nameof(direction));
		}

		Name = name;
	}

	public bool TryInteract(Player player, out string message)
	{
		ArgumentNullException.ThrowIfNull(player);
		if (IsActivated)
		{
			message = $"The passage controlled by the {Name} is already open.";
			return false;
		}

		_source.Connect(_direction, _destination);
		IsActivated = true;
		message = $"You pull the {Name}. A passage opens between {_source.Name} and {_destination.Name}.";
		return true;
	}
}
