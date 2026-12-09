namespace AdventureGame;

public sealed class Game
{
	private readonly Dictionary<string, ICommand> _commands;
	private readonly List<Room> _rooms;

	public Player Player { get; }
	public Room Entrance { get; }
	public IReadOnlyList<Room> Rooms => _rooms.AsReadOnly();
	public Item Treasure { get; }
	public TreasureChest TreasureChest { get; }
	public Grue Grue { get; } = new();
	public bool IsOver { get; private set; }

	public Game()
	{
		Item ironKey = new ItemInstance("Iron Key", "A heavy key with an iron bow.");
		Item chestKey = new ItemInstance("Chest Key", "A small key decorated with a treasure motif.");
		Treasure = new ItemInstance("Treasure", "A priceless jewel recovered from the dungeon.");
		Entrance = new Room("Entrance", "A dry stone chamber with daylight spilling through the doorway.");
		Room gallery = new("Gallery", "A long gallery lined with faded banners.");
		Room archive = new("Archive", "Dust-covered chronicles fill the shelves.", isDark: true);
		Room storage = new("Storage", "A compact storeroom filled with old supplies.");
		Room workshop = new("Workshop", "A quiet workshop lined with tools and benches.");
		Room innerHall = new("Inner Hall", "A quiet hall behind the workshop.");
		Entrance.Connect(Room.East, gallery);
		gallery.Connect(Room.North, archive);
		gallery.Connect(Room.East, storage);
		gallery.AttachDoor(Room.North, new Door("Oak Door"));
		gallery.AttachDoor(Room.East, new Door("Iron Door", ironKey));
		storage.PlaceInteractable(new Lever("Lever", storage, workshop, Room.North));
		workshop.Connect(Room.East, innerHall);
		workshop.PlaceCreature(new Goblin("Goblin", Room.East));
		innerHall.PlaceItem(chestKey);
		TreasureChest = new TreasureChest("Treasure Chest", chestKey, Treasure);
		innerHall.PlaceChest(TreasureChest);
		storage.PlaceItem(new Weapon("Weapon", "A sturdy weapon suitable for defending yourself."));
		workshop.PlaceItem(new Potion("Potion", "A restorative potion with a vivid red hue."));

		gallery.PlaceItem(new ItemInstance("Old Coin", "A tarnished coin stamped with a forgotten crest."));
		gallery.PlaceItem(new ItemInstance("Copper Ring", "A small ring with a dull copper finish."));
		archive.PlaceItem(new ItemInstance("Brass Token", "A square brass token etched with a small tower."));
		archive.PlaceItem(ironKey);
		gallery.PlaceItem(new Lamp("Lamp", "A sturdy oil lamp with a brass handle."));

		Player = new Player(Entrance);
		_rooms = new List<Room> { Entrance, gallery, archive, storage, workshop, innerHall };
		_commands = new ICommand[]
		{
			new GoCommand(),
			new LookCommand(),
			new TakeCommand(),
			new DropCommand(),
			new InventoryCommand(),
			new UseCommand(),
			new OpenCommand(),
			new InteractCommand(),
			new MapCommand()
		}.ToDictionary(command => command.Verb, StringComparer.Ordinal);
	}

	public string ProcessCommand(string? input)
	{
		if (IsOver)
		{
			return "The game has ended.";
		}

		string[] words = input?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
		if (words.Length == 0)
		{
			return "Enter a command. Try GO, LOOK, TAKE, DROP, INVENTORY, or QUIT.";
		}

		string verb = words[0].ToUpperInvariant();
		string[] arguments = words.Skip(1).ToArray();
		if (verb == "QUIT")
		{
			if (arguments.Length != 0)
			{
				return "QUIT takes no arguments.";
			}

			IsOver = true;
			return "You leave the dungeon.";
		}

		if (!_commands.TryGetValue(verb, out ICommand? command))
		{
			return "Unknown command. Try GO, LOOK, TAKE, DROP, USE, OPEN, INTERACT, MAP, INVENTORY, or QUIT.";
		}

		if (!command.HasValidArguments(arguments))
		{
			return $"Invalid {verb} command. Check the required arguments.";
		}

		if (Player.IsDefeated)
		{
			IsOver = true;
			return "You are defeated.";
		}

		if (IsUnlit(Player.CurrentRoom) && !IsDarknessSafeAction(verb, arguments))
		{
			Player.Defeat();
			IsOver = true;
			return DescribeGrueAttack(verb);
		}

		CommandResult result = command.Execute(this, arguments);
		if (Player.IsDefeated)
		{
			IsOver = true;
			return result.Message;
		}

		if (Player.Carries(Treasure))
		{
			IsOver = true;
			return $"{result.Message}{Environment.NewLine}You recovered the Treasure. Victory!";
		}

		return result.ShowRoom ? $"{result.Message}{Environment.NewLine}{DescribeCurrentRoom()}" : result.Message;
	}

	public string DescribeCurrentRoom() => DescribeRoom(Player);

	public static string DescribeRoom(Player player)
	{
		ArgumentNullException.ThrowIfNull(player);
		Room room = player.CurrentRoom;
		if (room.IsDark && !Program.HasLight(player))
		{
			return $"{room.Name} is dark. You cannot see anything.";
		}

		string exits = string.Join(
			Environment.NewLine,
			new[]
			{
				$"  NORTH: {room.NorthRoom?.Name ?? "(none)"}",
				$"  SOUTH: {room.SouthRoom?.Name ?? "(none)"}",
				$"  EAST: {room.EastRoom?.Name ?? "(none)"}",
				$"  WEST: {room.WestRoom?.Name ?? "(none)"}"
			});
		string items = room.Items.Count == 0
			? "  Items: (none)"
			: $"  Items: {string.Join(", ", room.Items.Select(item => item.Name))}";
		string doors = room.Doors.Count == 0
			? ""
			: $"{Environment.NewLine}  Doors: {string.Join(", ", room.Doors.Select(door => $"{door.Name} ({door.StateDescription})"))}";
		string interactables = room.Interactables.Count == 0
			? ""
			: $"{Environment.NewLine}  Interactables: {string.Join(", ", room.Interactables.Select(interactable => interactable.Name))}";
		string creatures = room.Creatures.Count == 0
			? ""
			: $"{Environment.NewLine}  Creatures: {string.Join(", ", room.Creatures.Select(creature => creature.Name))}";
		string chests = room.Chests.Count == 0
			? ""
			: $"{Environment.NewLine}  Containers: {string.Join(", ", room.Chests.Select(chest => $"{chest.Name} ({chest.StateDescription})"))}";
		return $"{room.Name}: {room.Description}{Environment.NewLine}{exits}{Environment.NewLine}{items}{doors}{interactables}{creatures}{chests}";
	}

	public string DescribeInventory() => Player.Inventory.Count == 0
		? "Inventory: (empty)"
		: $"Inventory:{Environment.NewLine}{string.Join(Environment.NewLine, Player.Inventory.Select(item => $"  - {item.Name}: {item.Description}"))}";

	public string DescribeMap()
	{
		return string.Join(
			Environment.NewLine,
			_rooms.Select(room =>
			{
				string exits = string.Join(
					", ",
					new[]
					{
						(Room.North, room.NorthRoom),
						(Room.South, room.SouthRoom),
						(Room.East, room.EastRoom),
						(Room.West, room.WestRoom)
					}
					.Where(exit => exit.Item2 is not null)
					.Select(exit =>
					{
						Door? door = room.GetDoor(exit.Item1);
						string passage = door is null
							? "open passage"
							: $"{door.Name} {door.StateDescription}";
						return $"{exit.Item1} {exit.Item2!.Name} ({passage})";
					}));
				return $"{room.Name}: {exits}";
			}));
	}

	private bool IsUnlit(Room room) => room.IsDark && !Program.HasLight(Player);

	private bool IsDarknessSafeAction(string verb, IReadOnlyList<string> arguments)
	{
		if (verb == "GO" &&
			Player.EntryExitDirection is not null &&
			Room.NormalizeDirection(arguments[0]) == Player.EntryExitDirection)
		{
			return true;
		}

		if (verb == "USE" && arguments.Count == 1)
		{
			string itemName = arguments[0];
			return Player.Inventory.OfType<Lamp>().Any(
				lamp => !lamp.IsOn && Room.NameMatches(lamp.Name, itemName));
		}

		return false;
	}

	private string DescribeGrueAttack(string verb)
	{
		string attempt = verb switch
		{
			"GO" => "you stumble forward, unable to find your way",
			"TAKE" => "you reach blindly into the dark",
			"DROP" => "you fumble in the darkness",
			"USE" => "you try to use something in the darkness",
			"OPEN" => "you search blindly for something to open",
			"INTERACT" => "you reach toward something unseen",
			"LOOK" => "you strain to see through the darkness",
			"INVENTORY" => "you become distracted by your belongings",
			_ => "you move carelessly through the darkness"
		};
		return $"{Grue.Name} attacks as {attempt}. You are defeated.";
	}

	public void Run(TextReader input, TextWriter output)
	{
		output.WriteLine("Adventure Game");
		output.WriteLine("Commands: GO <direction>, LOOK, TAKE <item>, DROP <item>, USE <item> [ON <target>], OPEN <object>, INTERACT <object>, MAP, INVENTORY, QUIT.");
		output.WriteLine(DescribeCurrentRoom());
		while (!IsOver)
		{
			output.Write("> ");
			string? line = input.ReadLine();
			if (line is null)
			{
				output.WriteLine("Input ended. Closing the game.");
				break;
			}

			output.WriteLine(ProcessCommand(line));
		}
	}
}
