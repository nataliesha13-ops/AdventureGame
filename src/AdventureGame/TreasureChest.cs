namespace AdventureGame;

public sealed class TreasureChest : IOpenable
{
	private Room? _room;
	private Item? _treasure;

	public string Name { get; }
	public Item RequiredKey { get; }
	public bool IsLocked { get; private set; } = true;
	public bool IsOpen { get; private set; }
	public Item? ContainedTreasure => _treasure;

	public TreasureChest(string name, Item requiredKey, Item treasure)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		Name = name;
		RequiredKey = requiredKey ?? throw new ArgumentNullException(nameof(requiredKey));
		_treasure = treasure ?? throw new ArgumentNullException(nameof(treasure));
	}

	public bool TryOpen(Player player, out string message)
	{
		ArgumentNullException.ThrowIfNull(player);
		if (IsOpen)
		{
			message = $"{Name} is already open.";
			return false;
		}

		if (!player.Carries(RequiredKey))
		{
			message = $"{Name} is locked. You need its key.";
			return false;
		}

		Room room = _room ?? throw new InvalidOperationException("The chest must be placed in a room before it can be opened.");
		Item treasure = _treasure ?? throw new InvalidOperationException("The chest has already released its treasure.");
		room.PlaceItem(treasure);
		_treasure = null;
		IsLocked = false;
		IsOpen = true;
		message = $"You unlock and open the {Name}. The Treasure is now in {room.Name}.";
		return true;
	}

	internal void SetRoom(Room room)
	{
		if (_room is not null)
		{
			throw new InvalidOperationException("A chest can only be placed in one room.");
		}

		_room = room;
	}

	public string StateDescription => IsLocked ? "locked" : IsOpen ? "open" : "closed";
}
