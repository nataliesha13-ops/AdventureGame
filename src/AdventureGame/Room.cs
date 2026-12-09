namespace AdventureGame;

public sealed class Room
{
	public const string North = "NORTH";
	public const string South = "SOUTH";
	public const string East = "EAST";
	public const string West = "WEST";

	private readonly Dictionary<string, Room> _exits = new(StringComparer.Ordinal);
	private readonly Dictionary<string, Door> _doors = new(StringComparer.Ordinal);
	private readonly List<Item> _items = new();
	private readonly List<IInteractable> _interactables = new();
	private readonly List<Creature> _creatures = new();
	private readonly List<TreasureChest> _chests = new();

	public string Name { get; }
	public string Description { get; }
	public bool IsDark { get; }
	public IReadOnlyList<Item> Items => _items.AsReadOnly();
	public Room? NorthRoom => GetNeighbor(North);
	public Room? SouthRoom => GetNeighbor(South);
	public Room? EastRoom => GetNeighbor(East);
	public Room? WestRoom => GetNeighbor(West);
	public IReadOnlyList<Door> Doors => _doors.Values.Distinct().ToArray();
	public IReadOnlyList<IInteractable> Interactables => _interactables.AsReadOnly();
	public IReadOnlyList<Creature> Creatures => _creatures.AsReadOnly();
	public IReadOnlyList<Goblin> Goblins => _creatures.OfType<Goblin>().ToArray();
	public IReadOnlyList<Lever> Levers => _interactables.OfType<Lever>().ToArray();
	public IReadOnlyList<TreasureChest> Chests => _chests.AsReadOnly();

	public Room(string name, string description, bool isDark = false)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		ArgumentException.ThrowIfNullOrWhiteSpace(description);
		Name = name;
		Description = description;
		IsDark = isDark;
	}

	public Room? GetNeighbor(string? direction)
	{
		string normalized = NormalizeDirection(direction);
		return normalized.Length > 0 && _exits.TryGetValue(normalized, out Room? room)
			? room
			: null;
	}

	public void Connect(string direction, Room neighbor)
	{
		ArgumentNullException.ThrowIfNull(neighbor);
		string normalized = NormalizeDirection(direction);
		if (normalized.Length == 0)
		{
			throw new ArgumentException("Use NORTH, SOUTH, EAST, or WEST.", nameof(direction));
		}

		if (ReferenceEquals(this, neighbor))
		{
			throw new InvalidOperationException("A room cannot be connected to itself.");
		}

		string opposite = Opposite(normalized);
		EnsureAvailable(normalized, neighbor);
		neighbor.EnsureAvailable(opposite, this);
		_exits[normalized] = neighbor;
		neighbor._exits[opposite] = this;
	}

	public void PlaceItem(Item item)
	{
		ArgumentNullException.ThrowIfNull(item);
		if (_items.Any(existing => ReferenceEquals(existing, item)))
		{
			throw new InvalidOperationException("This room already contains that item.");
		}
		_items.Add(item);
	}

	public Door? GetDoor(string? direction)
	{
		string normalized = NormalizeDirection(direction);
		return normalized.Length > 0 && _doors.TryGetValue(normalized, out Door? door)
			? door
			: null;
	}

	public Door? FindDoor(string? name) =>
		Doors.FirstOrDefault(door => NameMatches(door.Name, name));

	public IOpenable? FindOpenable(string? name) =>
		(IOpenable?)FindDoor(name) ??
		_chests.FirstOrDefault(chest => NameMatches(chest.Name, name));

	public void PlaceInteractable(IInteractable interactable)
	{
		ArgumentNullException.ThrowIfNull(interactable);
		if (_interactables.Any(existing => ReferenceEquals(existing, interactable)))
		{
			throw new InvalidOperationException("This room already contains that interactable.");
		}

		_interactables.Add(interactable);
	}

	public IInteractable? FindInteractable(string? name) =>
		_interactables.FirstOrDefault(interactable => NameMatches(interactable.Name, name));

	public Lever? FindLever(string? name) =>
		_interactables.OfType<Lever>().FirstOrDefault(lever => NameMatches(lever.Name, name));

	public void PlaceCreature(Creature creature)
	{
		ArgumentNullException.ThrowIfNull(creature);
		if (_creatures.Any(existing => ReferenceEquals(existing, creature)))
		{
			throw new InvalidOperationException("This room already contains that creature.");
		}

		_creatures.Add(creature);
	}

	public Creature? FindCreature(string? name) =>
		_creatures.FirstOrDefault(creature => NameMatches(creature.Name, name));

	public Goblin? FindGoblin(string? name) =>
		_creatures.OfType<Goblin>().FirstOrDefault(goblin => NameMatches(goblin.Name, name));

	public Goblin? FindGuard(string? direction)
	{
		string normalized = NormalizeDirection(direction);
		return _creatures.OfType<Goblin>().FirstOrDefault(
			goblin => goblin.GuardedDirection == normalized);
	}

	internal void RemoveCreature(Creature creature)
	{
		int index = _creatures.FindIndex(existing => ReferenceEquals(existing, creature));
		if (index < 0)
		{
			throw new InvalidOperationException("This room does not contain that creature.");
		}
		_creatures.RemoveAt(index);
	}

	public void PlaceChest(TreasureChest chest)
	{
		ArgumentNullException.ThrowIfNull(chest);
		if (_chests.Any(existing =>
			ReferenceEquals(existing, chest) || NameMatches(existing.Name, chest.Name)))
		{
			throw new InvalidOperationException("This room already contains a chest with that identity or name.");
		}

		chest.SetRoom(this);
		_chests.Add(chest);
	}

	public void AttachDoor(string direction, Door door)
	{
		ArgumentNullException.ThrowIfNull(door);
		string normalized = NormalizeDirection(direction);
		if (normalized.Length == 0 || !_exits.TryGetValue(normalized, out Room? neighbor))
		{
			throw new ArgumentException("A door must be attached to an existing exit.", nameof(direction));
		}

		string opposite = Opposite(normalized);
		if ((_doors.TryGetValue(normalized, out Door? here) && !ReferenceEquals(here, door)) ||
			(neighbor._doors.TryGetValue(opposite, out Door? there) && !ReferenceEquals(there, door)))
		{
			throw new InvalidOperationException("That passage already has a different door.");
		}

		_doors[normalized] = door;
		neighbor._doors[opposite] = door;
	}

	internal void RemoveItem(Item item)
	{
		ArgumentNullException.ThrowIfNull(item);
		int index = _items.FindIndex(existing => ReferenceEquals(existing, item));
		if (index < 0)
		{
			throw new InvalidOperationException("This room does not contain that item.");
		}

		_items.RemoveAt(index);
	}

	public Item? FindItem(string? name) =>
		_items.FirstOrDefault(item => NameMatches(item.Name, name));

	internal static bool NameMatches(string objectName, string? targetName) =>
		string.Equals(objectName, targetName?.Trim(), StringComparison.OrdinalIgnoreCase);

	internal static string NormalizeDirection(string? direction)
	{
		string normalized = direction?.Trim().ToUpperInvariant() ?? "";
		return normalized is North or South or East or West ? normalized : "";
	}

	internal static string Opposite(string direction) => direction switch
	{
		North => South,
		South => North,
		East => West,
		West => East,
		_ => throw new ArgumentException("Use NORTH, SOUTH, EAST, or WEST.", nameof(direction))
	};

	private void EnsureAvailable(string direction, Room neighbor)
	{
		if (_exits.TryGetValue(direction, out Room? existing) &&
			!ReferenceEquals(existing, neighbor))
		{
			throw new InvalidOperationException("That exit is already connected.");
		}
	}
}
