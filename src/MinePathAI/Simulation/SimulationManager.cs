using System.Drawing;
using MinePathAI.Agents;
using MinePathAI.Algorithms;
using MinePathAI.Steering;
using MinePathAI.Traffic;
using MinePathAI.World;

namespace MinePathAI.Simulation;

public sealed class SimulationManager
{
	private readonly SimulationConfig _config;
	private readonly GridWorld _world;
	private readonly IPathfinder _pathfinder;
	private readonly TrafficManager _traffic;
	private readonly List<IAgent> _agents = new();
	private readonly Random _random;
	private int _tick;

	public SimulationManager(SimulationConfig config)
	{
		_config = config;
		_random = new Random(config.ReseedMs);
		_world = new GridWorld(config.GridWidth, config.GridHeight);
		PlaceObstacles(config.ObstacleCount);
		_pathfinder = new AStarPathfinder();
		_traffic = new TrafficManager();
		InitializeAgents(config.AgentCount);
		_traffic.RegisterAgents(_agents);
	}

	public void Run()
	{
		PrintHeader();
		for (_tick = 0; _tick < _config.MaxTicks; _tick++)
		{
			if (_tick % _config.RepathIntervalTicks == 0) RepathAll();
			Step();
			Render();
			Thread.Sleep(_config.TickMs);
		}
	}

	private void InitializeAgents(int count)
	{
		for (var i = 0; i < count; i++)
		{
			var start = RandomFreeCell();
			var steerer = new LocalAvoidanceSteerer(_world);
			var agent = new VehicleAgent($"Truck-{i+1}", start, steerer);
			agent.SetGoal(RandomFreeCell());
			_agents.Add(agent);
		}
	}

	private void RepathAll()
	{
		foreach (var a in _agents)
		{
			if (a.HasArrived)
			{
				// Assign a new random goal when arrived
				a.SetGoal(RandomFreeCell());
			}
			var path = _pathfinder.FindPath(_world, a.GridPosition, a.Goal);
			a.SetPath(path);
		}
	}

	private void Step()
	{
		var ordered = _traffic.OrderForConflicts(_agents);
		foreach (var a in ordered)
		{
			var neighbors = _agents.Where(n => n.Id != a.Id).ToList();
			a.Tick(neighbors);
		}
	}

	private void PlaceObstacles(int count)
	{
		var placed = 0;
		while (placed < count)
		{
			var p = new Point(_random.Next(_world.Width), _random.Next(_world.Height));
			if (_world.IsWalkable(p))
			{
				_world.SetBlocked(p);
				placed++;
			}
		}
	}

	private Point RandomFreeCell()
	{
		while (true)
		{
			var p = new Point(_random.Next(_world.Width), _random.Next(_world.Height));
			if (_world.IsWalkable(p) && _agents.All(a => a.GridPosition != p)) return p;
		}
	}

	private void Render()
	{
		Console.CursorVisible = false;
		Console.SetCursorPosition(0, 0);
		for (var y = 0; y < _world.Height; y++)
		{
			for (var x = 0; x < _world.Width; x++)
			{
				var p = new Point(x, y);
				if (!_world.IsWalkable(p))
				{
					Console.Write('#');
					continue;
				}
				var a = _agents.FirstOrDefault(a => a.GridPosition == p);
				if (a != null)
				{
					Console.Write('A');
				}
				else Console.Write('.');
			}
			Console.WriteLine();
		}
		Console.WriteLine($"Tick: {_tick}   Agents arrived: {_agents.Count(a => a.HasArrived)}/{_agents.Count}");
	}

	private static void PrintHeader()
	{
		Console.Clear();
		Console.WriteLine("MinePath AI - Real-Time Multi-Agent Mining Simulation (Console MVP)");
		Console.WriteLine("Press Ctrl+C to exit\n");
	}
}


