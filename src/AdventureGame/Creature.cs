namespace AdventureGame;

public abstract class Creature
{
	public string Name { get; }

	protected Creature(string name)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		Name = name;
	}
}

public sealed class Goblin : Creature
{
	public string GuardedDirection { get; }

	public Goblin(string name, string guardedDirection) : base(name)
	{
		GuardedDirection = Room.NormalizeDirection(guardedDirection);
		if (GuardedDirection.Length == 0)
		{
			throw new ArgumentException("A Goblin must guard a cardinal direction.", nameof(guardedDirection));
		}
	}
}

public sealed class Grue : Creature
{
	public Grue() : base("Grue")
	{
	}
}
