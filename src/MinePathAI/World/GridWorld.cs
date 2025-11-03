using System.Drawing;

namespace MinePathAI.World;

public sealed class GridWorld
{
	private readonly bool[,] _walkable;
	public int Width { get; }
	public int Height { get; }

	public GridWorld(int width, int height)
	{
		Width = width;
		Height = height;
		_walkable = new bool[width, height];
		for (var x = 0; x < width; x++)
		for (var y = 0; y < height; y++)
		{
			_walkable[x, y] = true;
		}
	}

	public bool InBounds(Point p) => p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height;
	public bool IsWalkable(Point p) => InBounds(p) && _walkable[p.X, p.Y];
	public void SetBlocked(Point p) { if (InBounds(p)) _walkable[p.X, p.Y] = false; }
	public void SetWalkable(Point p) { if (InBounds(p)) _walkable[p.X, p.Y] = true; }

	public IEnumerable<Point> Neighbors4(Point p)
	{
		var candidates = new[]
		{
			new Point(p.X + 1, p.Y),
			new Point(p.X - 1, p.Y),
			new Point(p.X, p.Y + 1),
			new Point(p.X, p.Y - 1)
		};
		foreach (var c in candidates)
		{
			if (IsWalkable(c)) yield return c;
		}
	}
}


