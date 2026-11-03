namespace AdventureGame;

public class Player
{
	private Room _currentRoom;

	public Room CurrentRoom => _currentRoom;

	private readonly List<Item> _inventory = new();

	public IReadOnlyList<Item> Inventory => _inventory.AsReadOnly();

	public Player(Room startingRoom)
	{
		_currentRoom = startingRoom ??
				throw new ArgumentNullException(nameof(startingRoom));
	}

	public bool TryMove(string? direction, out string message)
	{
		string normalized = direction?.Trim().ToUpperInvariant() ?? "";

		if (normalized != "NORTH" &&
				normalized != "SOUTH" &&
				normalized != "EAST" &&
				normalized != "WEST")
		{
			message = $"Unknown direction {normalized}. Choose NORTH, SOUTH, EAST, or WEST.";
			return false;
		}

		Room? destination = _currentRoom.GetNeighbor(normalized);

		if (destination is null)
		{
			message = $"There is no exit {normalized} from {_currentRoom.Name}.";
			return false;
		}

		_currentRoom = destination;
		message = $"You move {normalized} to {_currentRoom.Name}.";
		return true;
	}

	public bool TryTake(string? itemName, out string message)
	{
		string target = itemName?.Trim() ?? "";

		if (target.Length == 0)
		{
			message = "Specify the item you want to take.";
			return false;
		}

		Item? available = CurrentRoom.FindItem(target);

		if (available is null)
		{
			message = $"There is no {target} in {CurrentRoom.Name}.";
			return false;
		}

		bool alreadyCarried = _inventory.Exists(item =>
				string.Equals(
						item.Name,
						available.Name,
						StringComparison.OrdinalIgnoreCase));

		if (alreadyCarried)
		{
			message = $"You are already carrying {available.Name}.";
			return false;
		}

		CurrentRoom.RemoveItem(available);

		_inventory.Add(available);

		message = $"You take the {available.Name}.";
		return true;
	}

	public bool TryDrop(string? itemName, out string message)
	{
		string target = itemName?.Trim() ?? "";

		if (target.Length == 0)
		{
			message = "Specify the item you want to drop.";
			return false;
		}

		int matchIndex = _inventory.FindIndex(item =>
				string.Equals(
						item.Name,
						target,
						StringComparison.OrdinalIgnoreCase));

		if (matchIndex < 0)
		{
			message = $"You are not carrying {target}.";
			return false;
		}

		Item item = _inventory[matchIndex];

		CurrentRoom.PlaceItem(item);

		_inventory.RemoveAt(matchIndex);

		message = $"You drop the {item.Name}.";
		return true;
	}
}