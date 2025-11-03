# MinePath AI - Real-Time Multi-Agent Mining Simulation (MVP)

A clean MVP demonstrating global routing (A*), local collision avoidance, and simple priority-based traffic management for multiple autonomous mining vehicles on a 2D grid.

## Run locally

```bash
# from the workspace root
cd src/MinePathAI

# build & run
dotnet run

# customize
dotnet run -- --agents 8 --obstacles 200 --ticks 3000 --tickMs 40
```

Requirements: .NET 8 SDK.

## Features
- Global routing: A* on a grid world
- Local avoidance: simple vector-like intent with occupancy checks and side-steps
- Traffic management: fixed priority ordering for conflict resolution
- Real-time loop: ASCII renderer for the grid, obstacles `#`, agents `A`, free cells `.`

## Architecture (S.O.L.I.D.)
- `Algorithms/AStarPathfinder.cs`: A* path calculation only
- `Steering/LocalAvoidanceSteerer.cs`: steering/avoidance only
- `Traffic/TrafficManager.cs`: priority and simple yielding logic
- `Agents/IAgent.cs` + `Agents/VehicleAgent.cs`: extensible agent interface and concrete vehicle
- `World/GridWorld.cs`: world representation and walkability
- `Simulation/SimulationManager.cs`: high-level flow, tick loop, rendering

## Configuration
Default config is set in `Simulation/SimulationConfig.cs`. CLI flags override defaults:
- `--agents N`, `--obstacles N`, `--ticks N`, `--tickMs N`

## Roadmap
- Smarter avoidance (time-to-collision prediction)
- Dynamic priorities and intersection control
- Unity 2022 LTS visual scene with the same logic layer
- Optional persistence of runs to SQL

## Optional SQL schema
See `db/schema.sql` for a starter schema to store runs and vehicle profiles.

## License
MIT


"# MinePathAI" 
