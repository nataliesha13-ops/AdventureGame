using AdventureGame;

Room entrance = new Room(
		"Entrance",
		"A dry stone chamber with daylight spilling through the doorway.");

Room gallery = new Room(
		"Gallery",
		"A long gallery lined with faded banners.");

Room archive = new Room(
		"Archive",
		"An archive whose shelves hold dust-covered chronicles.");

entrance.Connect("EAST", gallery);
gallery.Connect("NORTH", archive);

Item oldCoin = new Item(
		"Old Coin",
		"A tarnished coin stamped with a forgotten crest.");

Item brassToken = new Item(
		"Brass Token",
		"A square brass token etched with a small tower.");

Item copperRing = new Item(
		"Copper Ring",
		"A small ring with a dull copper finish.");

gallery.PlaceItem(oldCoin);
gallery.PlaceItem(copperRing);
archive.PlaceItem(brassToken);

string entranceBefore = entrance.Description;
gallery.Description = "A long gallery with a freshly opened skylight.";

Console.WriteLine("Independent-state demonstration:");
Console.WriteLine(
		$"Entrance description unchanged: {entrance.Description == entranceBefore}");
Console.WriteLine(
		$"Entrance and Gallery are distinct: {!ReferenceEquals(entrance, gallery)}");
Console.WriteLine(
		$"Entrance EAST refers to Gallery: {ReferenceEquals(entrance.East, gallery)}");
Console.WriteLine();

Player player = new Player(entrance);

Console.WriteLine("Adventure Game — Inventory Lab");
Console.WriteLine(
		"Commands: GO <direction>, LOOK, TAKE <item name>, DROP <item name>, INVENTORY, QUIT.");

PrintRoom(player.CurrentRoom);

while (true)
{
	Console.Write("> ");

	string? input = Console.ReadLine();

	if (input is null)
	{
		Console.WriteLine("Input ended. Closing the game.");
		break;
	}

	string trimmed = input.Trim();

	if (trimmed.Length == 0)
	{
		Console.WriteLine(
				"Use GO <direction>, LOOK, TAKE <item name>, DROP <item name>, INVENTORY, or QUIT.");
		continue;
	}

	string[] words = trimmed.Split(
			(char[]?)null,
			StringSplitOptions.RemoveEmptyEntries);

	string command = words[0].ToUpperInvariant();

	if (command == "QUIT")
	{
		if (words.Length != 1)
		{
			Console.WriteLine("QUIT takes no arguments.");
			continue;
		}

		Console.WriteLine("You leave the dungeon.");
		break;
	}

	if (command == "LOOK")
	{
		if (words.Length != 1)
		{
			Console.WriteLine("LOOK takes no arguments.");
			continue;
		}

		PrintRoom(player.CurrentRoom);
		continue;
	}

	if (command == "TAKE")
	{
		if (words.Length < 2)
		{
			Console.WriteLine("Use TAKE followed by an item name.");
			continue;
		}

		string itemName =
				string.Join(" ", words, 1, words.Length - 1);

		player.TryTake(itemName, out string message);
		Console.WriteLine(message);
		continue;
	}

	if (command == "DROP")
	{
		if (words.Length < 2)
		{
			Console.WriteLine("Use DROP followed by an item name.");
			continue;
		}

		string itemName =
				string.Join(" ", words, 1, words.Length - 1);

		player.TryDrop(itemName, out string message);
		Console.WriteLine(message);
		continue;
	}

	if (command == "INVENTORY")
	{
		if (words.Length != 1)
		{
			Console.WriteLine("INVENTORY takes no arguments.");
			continue;
		}

		PrintInventory(player);
		continue;
	}

	if (command == "GO")
	{
		if (words.Length != 2)
		{
			Console.WriteLine(
					"Use GO followed by one direction: NORTH, SOUTH, EAST, or WEST.");
			continue;
		}

		bool moved = player.TryMove(words[1], out string message);

		Console.WriteLine(message);

		if (moved)
		{
			PrintRoom(player.CurrentRoom);
		}

		continue;
	}

	Console.WriteLine(
			"Use GO <direction>, LOOK, TAKE <item name>, DROP <item name>, INVENTORY, or QUIT.");
}

static void PrintRoom(Room room)
{
	Console.WriteLine($"{room.Name}: {room.Description}");
	Console.WriteLine($"  NORTH: {room.North?.Name ?? "(none)"}");
	Console.WriteLine($"  SOUTH: {room.South?.Name ?? "(none)"}");
	Console.WriteLine($"  EAST: {room.East?.Name ?? "(none)"}");
	Console.WriteLine($"  WEST: {room.West?.Name ?? "(none)"}");

	if (room.Items.Count == 0)
	{
		Console.WriteLine("  Items: (none)");
		return;
	}

	string itemList =
			string.Join(", ", room.Items.Select(item => item.Name));

	Console.WriteLine($"  Items: {itemList}");
}

static void PrintInventory(Player player)
{
	if (player.Inventory.Count == 0)
	{
		Console.WriteLine("Inventory: (empty)");
		return;
	}

	Console.WriteLine("Inventory:");

	foreach (Item item in player.Inventory)
	{
		Console.WriteLine(
				$"  - {item.Name}: {item.Description}");
	}
}