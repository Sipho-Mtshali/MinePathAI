using System.Drawing;
using MinePathAI.Agents;

namespace MinePathAI.Traffic;

public sealed class TrafficManager
{
	private readonly Dictionary<Guid, int> _priority = new();

	public void RegisterAgents(IEnumerable<IAgent> agents)
	{
		var i = 0;
		foreach (var a in agents)
		{
			_priority[a.Id] = i++;
		}
	}

	public IReadOnlyList<IAgent> OrderForConflicts(IEnumerable<IAgent> agents)
	{
		return agents.OrderBy(a => _priority.GetValueOrDefault(a.Id, int.MaxValue)).ToList();
	}

	public bool ShouldYield(IAgent a, IAgent b, Point contestedCell)
	{
		var pa = _priority.GetValueOrDefault(a.Id, int.MaxValue);
		var pb = _priority.GetValueOrDefault(b.Id, int.MaxValue);
		return pa > pb;
	}
}


