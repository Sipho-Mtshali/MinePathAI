using System.Drawing;
using MinePathAI.Agents;
using MinePathAI.World;

namespace MinePathAI.Steering;

public interface ILocalAvoidanceSteerer
{
	Point SelectNext(Point current, Point desiredNext, IReadOnlyList<IAgent> neighbors, IAgent self);
}

public sealed class LocalAvoidanceSteerer : ILocalAvoidanceSteerer
{
	private readonly GridWorld _world;

	public LocalAvoidanceSteerer(GridWorld world)
	{
		_world = world;
	}

	public Point SelectNext(Point current, Point desiredNext, IReadOnlyList<IAgent> neighbors, IAgent self)
	{
		if (desiredNext == current) return current;
		if (!IsOccupied(desiredNext, neighbors)) return desiredNext;

		// Try side steps (right, left, up, down preference)
		var candidates = new[]
		{
			new Point(current.X + Math.Sign(desiredNext.X - current.X), current.Y),
			new Point(current.X, current.Y + Math.Sign(desiredNext.Y - current.Y)),
			new Point(current.X - Math.Sign(desiredNext.X - current.X), current.Y),
			new Point(current.X, current.Y - Math.Sign(desiredNext.Y - current.Y))
		}.Distinct().Where(_world.IsWalkable).ToList();

		foreach (var c in candidates)
		{
			if (!IsOccupied(c, neighbors)) return c;
		}

		// Wait
		return current;
	}

	private static bool IsOccupied(Point p, IReadOnlyList<IAgent> agents)
	{
		for (var i = 0; i < agents.Count; i++)
		{
			if (agents[i].GridPosition == p) return true;
		}
		return false;
	}
}


