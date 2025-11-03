namespace MinePathAI.Simulation;

public sealed record SimulationConfig
{
	public int GridWidth { get; init; }
	public int GridHeight { get; init; }
	public int ObstacleCount { get; init; }
	public int AgentCount { get; init; }
	public int MaxTicks { get; init; }
	public int TickMs { get; init; }
	public int ReseedMs { get; init; }
	public int RepathIntervalTicks { get; init; }

	public static SimulationConfig Default()
	{
		return new SimulationConfig
		{
			GridWidth = 40,
			GridHeight = 24,
			ObstacleCount = 120,
			AgentCount = 6,
			MaxTicks = 2000,
			TickMs = 50,
			ReseedMs = 0,
			RepathIntervalTicks = 10
		};
	}
}


