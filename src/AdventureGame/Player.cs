namespace AdventureGame;

public enum HealthState
{
	Healthy,
	Wounded,
	Defeated
}

public sealed class Player
{
	private readonly List<Item> _inventory = new();

	public Room CurrentRoom { get; private set; }
	public IReadOnlyList<Item> Inventory => _inventory.AsReadOnly();
	public HealthState Health { get; private set; } = HealthState.Healthy;
	public string? EntryExitDirection { get; private set; }
	public bool IsDefeated => Health == HealthState.Defeated;

	public Player(Room startingRoom)
	{
		CurrentRoom = startingRoom ?? throw new ArgumentNullException(nameof(startingRoom));
	}

	public bool TryMove(string? direction, out string message)
	{
		string normalized = Room.NormalizeDirection(direction);
		if (normalized.Length == 0)
		{
			message = "Choose NORTH, SOUTH, EAST, or WEST.";
			return false;
		}

		Room? destination = CurrentRoom.GetNeighbor(normalized);
		if (destination is null)
		{
			message = $"There is no exit {normalized} from {CurrentRoom.Name}.";
			return false;
		}

		Goblin? guard = CurrentRoom.FindGuard(normalized);
		if (guard is not null)
		{
			ReceiveGoblinAttack(out message);
			return false;
		}

		Door? door = CurrentRoom.GetDoor(normalized);
		if (door is not null && !door.IsOpen)
		{
			message = $"{door.Name} is {door.StateDescription}; you cannot pass.";
			return false;
		}

		CurrentRoom = destination;
		EntryExitDirection = Room.Opposite(normalized);
		message = $"You move {normalized} to {CurrentRoom.Name}.";
		return true;
	}

	public bool TryTake(string? itemName, out string message)
	{
		Item? item = CurrentRoom.FindItem(itemName);
		if (item is null)
		{
			message = $"There is no {itemName?.Trim() ?? "item"} in {CurrentRoom.Name}.";
			return false;
		}

		CurrentRoom.RemoveItem(item);
		_inventory.Add(item);
		message = $"You take the {item.Name}.";
		return true;
	}

	public bool TryDrop(string? itemName, out string message)
	{
		int index = _inventory.FindIndex(item => Room.NameMatches(item.Name, itemName));
		if (index < 0)
		{
			message = $"You are not carrying {itemName?.Trim() ?? "that item"}.";
			return false;
		}

		Item item = _inventory[index];
		CurrentRoom.PlaceItem(item);
		_inventory.RemoveAt(index);
		message = $"You drop the {item.Name}.";
		return true;
	}

	public bool Carries(Item item) =>
		_inventory.Any(carried => ReferenceEquals(carried, item));

	internal bool TryRemoveItem(Item item)
	{
		int index = _inventory.FindIndex(carried => ReferenceEquals(carried, item));
		if (index < 0)
		{
			return false;
		}

		_inventory.RemoveAt(index);
		return true;
	}

	internal void Wound()
	{
		if (Health == HealthState.Healthy)
		{
			Health = HealthState.Wounded;
		}
		else if (Health == HealthState.Wounded)
		{
			Health = HealthState.Defeated;
		}
	}

	public bool ReceiveGoblinAttack(out string message)
	{
		Wound();
		message = Health == HealthState.Defeated
			? "The Goblin strikes again. You are defeated."
			: $"The Goblin blocks the way and wounds you. You remain in {CurrentRoom.Name}.";
		return Health == HealthState.Defeated;
	}

	internal void Heal()
	{
		if (Health == HealthState.Wounded)
		{
			Health = HealthState.Healthy;
		}
	}

	internal void Defeat() => Health = HealthState.Defeated;
}
