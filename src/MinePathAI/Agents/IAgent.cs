using System.Drawing;

namespace MinePathAI.Agents;

public interface IAgent
{
	Guid Id { get; }
	string Name { get; }
	Point GridPosition { get; }
	Point Goal { get; }
	bool HasArrived { get; }

	void SetGoal(Point goal);
	void SetPath(IReadOnlyList<Point> path);
	void Tick(IReadOnlyList<IAgent> neighbors);
}


