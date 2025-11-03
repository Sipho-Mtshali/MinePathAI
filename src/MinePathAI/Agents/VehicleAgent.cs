using System.Drawing;
using MinePathAI.Steering;

namespace MinePathAI.Agents;

public sealed class VehicleAgent : IAgent
{
	private readonly ILocalAvoidanceSteerer _steerer;
	private readonly Queue<Point> _path = new();

	public Guid Id { get; } = Guid.NewGuid();
	public string Name { get; }
	public Point GridPosition { get; private set; }
	public Point Goal { get; private set; }
	public bool HasArrived => GridPosition == Goal;

	public VehicleAgent(string name, Point start, ILocalAvoidanceSteerer steerer)
	{
		Name = name;
		GridPosition = start;
		Goal = start;
		_steerer = steerer;
	}

	public void SetGoal(Point goal) => Goal = goal;
	public void SetPath(IReadOnlyList<Point> path)
	{
		_path.Clear();
		for (var i = 1; i < path.Count; i++) _path.Enqueue(path[i]);
	}

	public void Tick(IReadOnlyList<IAgent> neighbors)
	{
		if (HasArrived) return;
		var desired = _path.Count > 0 ? _path.Peek() : GridPosition;
		var next = _steerer.SelectNext(GridPosition, desired, neighbors, this);
		if (next == GridPosition && _path.Count > 0)
		{
			// cannot move, try wait
			return;
		}
		GridPosition = next;
		if (_path.Count > 0 && GridPosition == _path.Peek()) _path.Dequeue();
	}
}


