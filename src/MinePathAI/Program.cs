using MinePathAI.Simulation;

namespace MinePathAI;

internal static class Program
{
	private static void Main(string[] args)
	{
		var config = ParseArgs(args) ?? SimulationConfig.Default();
		var manager = new SimulationManager(config);
		manager.Run();
	}

	private static SimulationConfig? ParseArgs(string[] args)
	{
		if (args.Length == 0) return null;
		var cfg = SimulationConfig.Default();
		for (var i = 0; i < args.Length; i++)
		{
			switch (args[i])
			{
				case "--agents" when i + 1 < args.Length && int.TryParse(args[i + 1], out var a):
					cfg = cfg with { AgentCount = Math.Clamp(a, 1, 200) };
					i++;
					break;
				case "--obstacles" when i + 1 < args.Length && int.TryParse(args[i + 1], out var o):
					cfg = cfg with { ObstacleCount = Math.Clamp(o, 0, 10000) };
					i++;
					break;
				case "--ticks" when i + 1 < args.Length && int.TryParse(args[i + 1], out var t):
					cfg = cfg with { MaxTicks = Math.Clamp(t, 1, 1_000_000) };
					i++;
					break;
				case "--tickMs" when i + 1 < args.Length && int.TryParse(args[i + 1], out var ms):
					cfg = cfg with { TickMs = Math.Clamp(ms, 1, 1000) };
					i++;
					break;
			}
		}
		return cfg;
	}
}


