# Farming Simulation Game MVP

A complete, playable 3D farming simulation game prototype built in Unity. Players manage a farm, grow crops, raise animals, and trade on the market.

## Features

### Core Gameplay
- **Farm Management**: Plant, water, fertilize, and harvest 15+ crop types
- **Crop System**: 4-stage growth progression with realistic mechanics
- **Dynamic Weather**: 7 weather types affecting crop growth and gameplay
- **Economy System**: Dynamic market prices based on supply and demand
- **Save/Load**: Persistent game progress with JSON serialization
- **Time System**: Day/night cycle with 4 seasons

### Implemented Crops
Rice, Wheat, Corn, Tomato, Potato, Onion, Carrot, Chili, Cotton, Sugarcane, Strawberry, Watermelon, Pumpkin, Coffee, Tea

### Managers
- **GameManager**: Main game flow, coin/resource management
- **FarmManager**: Farm operations (planting, watering, harvesting)
- **WeatherManager**: Dynamic weather generation and effects
- **EconomyManager**: Market prices and crop trading
- **TimeManager**: Game clock and season progression
- **SaveSystem**: Game state persistence
- **CropDatabase**: Crop data and configuration

## Project Structure

```
FarmingGame/
├── Assets/
│   ├── Scripts/
│   │   ├── Managers/          # Core game managers
│   │   ├── Systems/           # Game systems (database, etc.)
│   │   ├── UI/                # User interface
│   │   ├── Player/            # Player controls
│   │   └── Data/              # Data structures
│   ├── Prefabs/               # Game object prefabs
│   ├── Scenes/                # Game scenes
│   ├── Materials/             # Material assets
│   └── Data/                  # Configuration files
├── Documentation/             # Project documentation
└── README.md
```

## Getting Started

### Prerequisites
- Unity 2022 LTS or later
- TextMesh Pro (included in Unity)

### Installation
1. Open the project in Unity 2022+
2. Open `Assets/Scenes/MainScene`
3. Click Play in the Editor

### Controls

**Keyboard (PC)**
- **Space**: Plant wheat in plot 0
- **W**: Water plot 0
- **H**: Harvest plot 0
- **P**: Pause game
- **R**: Resume game
- **S**: Save game

## Game Loop

1. **Start Game**: Player begins with 1000 coins and 10 plots of farmland
2. **Plant Crops**: Purchase seeds and plant crops in available plots
3. **Manage Farm**: Water, fertilize, and protect crops from disease
4. **Harvest**: When crops reach growth stage 4, harvest for resources
5. **Sell Crops**: Trade crops at the market for coins
6. **Expand**: Use coins to buy more land and equipment

## Core Mechanics

### Crop Growth
- 4 growth stages with hourly progression
- Water requirement: 5 units per stage
- Fertilizer requirement: 2 units per stage
- Crops wilt if not watered within 24 hours
- Harvest ready at stage 4

### Weather System
- **Sunny**: 25°C, good for growth (+20%)
- **Cloudy**: 20°C, neutral growth
- **Rain**: 15°C, reduced growth (-20%)
- **Storm**: 12°C, poor growth (-50%)
- **Fog**: 10°C, reduced growth (-30%)
- **Heatwave**: 35°C, poor growth (-40%)
- **Snow**: -5°C, minimal growth (-70%)

### Economy
- Crop prices change based on demand
- Selling crops increases supply, lowers price
- Market prices update daily
- Base prices range from 100-500 coins per crop

## Data Structures

### GameData
```csharp
public class GameData
{
    public int coins;
    public int gems;
    public int currentDay;
    public int currentHour;
    public string currentSeason;
    public List<PlotData> plots;
    public List<AnimalInstanceData> animals;
}
```

### CropData
```csharp
public class CropData
{
    public string cropId;
    public string cropName;
    public int growthStages;
    public float hoursPerStage;
    public int waterNeeded;
    public int seedCost;
    public int sellPrice;
}
```

## Extending the Game

### Adding New Crops
1. Add crop definition to `CropDatabase.InitializeDefaultDatabase()`
2. Define crop parameters (cost, price, growth stages)
3. New crops appear in shop immediately

Example:
```csharp
crops.Add(new CropData("barley", "Barley", 32, 160, 9));
```

### Adding New Weather Types
1. Add enum value to `WeatherManager.WeatherType`
2. Define weather conditions in `UpdateWeatherConditions()`
3. Define growth multiplier in `GetWeatherEffect()`

### Adding Animals
1. Use `AnimalData` and `AnimalManager` (framework provided)
2. Implement animal behaviors and products
3. Integrate with economy system

## Performance Optimization

- Crop updates run on simplified timestep
- JSON serialization for light save files
- Efficient list-based plot management
- No physics calculations (terrain-based)

## Known Limitations & Future Features

- No 3D graphics/terrain (use as foundation)
- Animals framework exists but not fully implemented
- Diseases framework in place (not fully interactive)
- UI is minimal (placeholder TextMesh Pro elements)
- No multiplayer yet
- Touch controls not implemented

## Testing

**Quick Test Sequence**:
1. Play game
2. Press Space to plant wheat
3. Press W multiple times to water
4. Wait ~2-3 minutes for growth stages
5. Press H to harvest when ready
6. Check coins increase after harvest

## File Locations

- Save files: `[Application.persistentDataPath]/game_save.json`
- Crop database: `[Application.persistentDataPath]/crops_database.json`
- Game scenes: `Assets/Scenes/`
- Scripts: `Assets/Scripts/[Category]/`

## Architecture Notes

### Singleton Pattern
All major managers use singleton pattern for global access:
- `GameManager.Instance`
- `FarmManager.Instance`
- `WeatherManager.Instance`
- `UIManager.Instance`

### Modular Design
Systems are loosely coupled and can be extended independently:
- Add new crops without modifying core logic
- Weather affects gameplay through multipliers
- Economy is independent of farm mechanics
- UI updates from manager data

## License & Credits

This is a learning project demonstrating:
- Game architecture and design patterns
- Save/load system implementation
- UI management in Unity
- Data-driven game design

## Next Steps

1. Create 3D terrain and farm visualization
2. Implement animal farming system
3. Add disease mechanics and treatments
4. Create comprehensive shop/UI
5. Add sound and visual effects
6. Optimize for mobile/Android
7. Implement multiplayer features
8. Add achievements and progression

---

**Version**: 0.1 MVP
**Platform**: PC (Unity Editor)
**Target Platforms**: PC, Android
