using System.Drawing;
using MinePathAI.World;

namespace MinePathAI.Algorithms;

public interface IPathfinder
{
	IReadOnlyList<Point> FindPath(GridWorld world, Point start, Point goal);
}

public sealed class AStarPathfinder : IPathfinder
{
	public IReadOnlyList<Point> FindPath(GridWorld world, Point start, Point goal)
	{
		if (!world.IsWalkable(start) || !world.IsWalkable(goal)) return Array.Empty<Point>();
		var frontier = new PriorityQueue<Point>();
		frontier.Enqueue(start, 0);
		var cameFrom = new Dictionary<Point, Point?> { [start] = null };
		var costSoFar = new Dictionary<Point, float> { [start] = 0 };

		while (frontier.Any())
		{
			var current = frontier.Dequeue();
			if (current == goal) break;
			foreach (var next in world.Neighbors4(current))
			{
				var newCost = costSoFar[current] + 1f;
				if (!costSoFar.TryGetValue(next, out var old) || newCost < old)
				{
					costSoFar[next] = newCost;
					var priority = newCost + Heuristic(next, goal);
					frontier.Enqueue(next, priority);
					cameFrom[next] = current;
				}
			}
		}

		if (!cameFrom.ContainsKey(goal)) return Array.Empty<Point>();
		var path = new List<Point>();
		var cur = goal;
		while (true)
		{
			path.Add(cur);
			if (cur == start) break;
			cur = cameFrom[cur]!.Value;
		}
		path.Reverse();
		return path;
	}

	private static float Heuristic(Point a, Point b)
	{
		return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
	}
}


