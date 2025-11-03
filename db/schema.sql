-- Optional SQL schema for MinePath AI

CREATE TABLE IF NOT EXISTS VehicleProfile (
    VehicleId TEXT PRIMARY KEY,
    Type TEXT NOT NULL,
    MaxSpeed REAL NOT NULL DEFAULT 1.0,
    Acceleration REAL NOT NULL DEFAULT 1.0,
    Notes TEXT
);

CREATE TABLE IF NOT EXISTS SimulationRun (
    RunId TEXT PRIMARY KEY,
    StartedAt DATETIME NOT NULL,
    GridWidth INTEGER NOT NULL,
    GridHeight INTEGER NOT NULL,
    AgentCount INTEGER NOT NULL,
    ObstacleCount INTEGER NOT NULL,
    TickMs INTEGER NOT NULL,
    MaxTicks INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS AgentStep (
    RunId TEXT NOT NULL,
    Tick INTEGER NOT NULL,
    AgentId TEXT NOT NULL,
    X INTEGER NOT NULL,
    Y INTEGER NOT NULL,
    PRIMARY KEY (RunId, Tick, AgentId)
);


