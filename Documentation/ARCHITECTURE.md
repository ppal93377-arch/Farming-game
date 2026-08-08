# Game Architecture Documentation

## System Overview

```
┌─────────────────────────────────────────────────────┐
│                  GameManager (Main)                 │
│         - Game State, Coins, Resources              │
│         - Save/Load, Pause/Resume                   │
└────────┬────────────────────────────────────────────┘
         │
    ┌────┴─────────────────────────────────────────────────────────┐
    │                                                               │
┌───▼──────────────┐  ┌──────────────────┐  ┌──────────────────┐  │
│ FarmManager      │  │ WeatherManager   │  │ EconomyManager   │  │
│ - Plot CRUD      │  │ - Weather Gen    │  │ - Market Prices  │  │
│ - Planting       │  │ - Growth Multipliers  │ - Supply/Demand      │
│ - Harvesting     │  │ - Temperature    │  │ - Transactions   │  │
└────────┬─────────┘  └──────────────────┘  └──────────────────┘  │
         │                                                        │
┌────────▼──────────────┐            ┌──────────────────────┐  │
│ CropDatabase         │            │ TimeManager          │  │
│ - Crop Definitions   │            │ - Game Clock         │  │
│ - Prices & Stats     │            │ - Season Progression │  │
│ - Database Loading   │            │ - Event Scheduling   │  │
└──────────────────────┘            └──────────────────────┘  │
                                                               │
                                    ┌──────────────────────┐  │
                                    │ SaveSystem           │  │
                                    │ - JSON Serialization │  │
                                    │ - Persistence        │  │
                                    └──────────────────────┘  │
                                                               │
                                    ┌──────────────────────┐  │
                                    │ UIManager            │──┘
                                    │ - HUD Display        │
                                    │ - Menu Display       │
                                    └──────────────────────┘
```

## Core Data Flow

### Planting Workflow
```
User Input (Space)
    ↓
GameController.HandleInput()
    ↓
FarmManager.PlantCrop(plotId, cropId)
    ↓
CropDatabase.GetCropData(cropId)
    ↓
GameManager.TrySpendCoins(seedCost)
    ↓
Crop instance created and added to plot
    ↓
GameManager.gameData updated
```

### Growth Workflow
```
Update Loop (every frame)
    ↓
FarmManager.UpdateAllPlots()
    ↓
Crop.Update(deltaTime)
    ↓
hoursGrown += deltaTime * 0.1
    ↓
currentStage = hoursGrown / hoursPerStage
    ↓
waterLevel--
    ↓
If waterLevel <= 0: isDiseased = true
    ↓
Crop wilts visually (handled in render layer)
```

### Harvest & Economy Workflow
```
User Input (H)
    ↓
GameController.HandleInput()
    ↓
FarmManager.HarvestPlot(plotId)
    ↓
Crop.Harvest() → returns yield amount
    ↓
EconomyManager.SellCrop(cropId, yield)
    ↓
GetCurrentPrice(cropId) * yield = coins
    ↓
GameManager.AddCoins()
    ↓
ReduceDemand(cropId) - market responds
    ↓
Plot cleared for replanting
```

### Save/Load Workflow
```
GameManager.SaveGame()
    ↓
SaveSystem.SaveGameData(gameData)
    ↓
JsonUtility.ToJson(gameData)
    ↓
File.WriteAllText([persistentDataPath]/game_save.json)
    
---

GameManager.LoadGame()
    ↓
SaveSystem.LoadGameData()
    ↓
File.ReadAllText([persistentDataPath]/game_save.json)
    ↓
JsonUtility.FromJson<GameData>(json)
    ↓
GameData reconstructed with all state
```

## Class Hierarchy & Responsibilities

### GameManager
**Responsibility**: Global game state and orchestration
**Key Methods**:
- `PauseGame()` / `ResumeGame()` - Time control
- `AddCoins(amount)` / `TrySpendCoins(amount)` - Resource management
- `SaveGame()` / `LoadGame()` - State persistence

**Dependencies**: SaveSystem, all other managers
**Accessed By**: All game systems

### FarmManager
**Responsibility**: Farm operations and plot management
**Key Methods**:
- `PlantCrop(plotId, cropId)` - Create new crop
- `WaterPlot(plotId)` - Increase water level
- `HarvestPlot(plotId)` - Get yield, clear plot

**Dependencies**: CropDatabase, GameManager, WeatherManager
**Accessed By**: GameController, UI systems

### WeatherManager
**Responsibility**: Environmental conditions and effects
**Key Methods**:
- `GetWeatherEffect(cropName)` - Return growth multiplier
- `ChangeWeather()` - Random daily weather

**Dependencies**: None (self-contained)
**Accessed By**: FarmManager (for growth calculations)

### EconomyManager
**Responsibility**: Market simulation and prices
**Key Methods**:
- `GetCurrentPrice(cropId)` - Return current sell price
- `SellCrop(cropId, quantity)` - Transact sale
- `UpdateMarketPrices()` - Daily price changes

**Dependencies**: CropDatabase, GameManager
**Accessed By**: UI, FarmManager

### TimeManager
**Responsibility**: Game time progression
**Key Methods**:
- `AdvanceHour()` - Increment game time
- `SetGameSpeed(speed)` - Control time scale

**Dependencies**: EconomyManager (daily updates)
**Accessed By**: Update loop via Update()

### CropDatabase
**Responsibility**: Data loading and crop definitions
**Key Methods**:
- `GetCropData(cropId)` - Retrieve crop definition
- `LoadDatabase()` / `SaveDatabase()` - Persistence

**Dependencies**: None
**Accessed By**: FarmManager, EconomyManager

### SaveSystem
**Responsibility**: Data serialization and file I/O
**Key Methods**:
- `SaveGameData(gameData)` - Write to JSON
- `LoadGameData()` - Read from JSON

**Dependencies**: None
**Accessed By**: GameManager

### UIManager
**Responsibility**: User interface display
**Key Methods**:
- `UpdateHUD()` - Refresh all UI elements
- `ShowShopUI()` - Display shop menu

**Dependencies**: GameManager, WeatherManager, TimeManager
**Accessed By**: Canvas elements

## Data Structures

### GameData (Serialized)
```csharp
public class GameData
{
    public int coins;                          // Player wealth
    public int gems;                           // Premium currency
    public int currentDay;                     // Game day counter
    public int currentHour;                    // Game hour (0-23)
    public string currentSeason;               // "Spring", "Summer", etc.
    public float farmLand;                     // Total owned land
    public List<PlotData> plots;               // All farm plots
    public List<AnimalInstanceData> animals;   // All farm animals
    public Dictionary<string, int> inventory;  // Item counts
    public List<EquipmentData> equipment;      // Owned equipment
}
```

### Crop (Runtime)
```csharp
public class Crop
{
    public CropData cropData;          // Reference data
    public int currentStage;           // 0 to growthStages
    public float hoursGrown;           // Total growth time
    public int waterLevel;             // 0 to waterNeeded
    public int fertilizerLevel;        // 0 to fertilizerNeeded
    public bool isDiseased;            // Status flag
    public float stageCompletionPercent; // 0 to 1 for UI
}
```

### CropData (Configuration)
```csharp
public class CropData
{
    public string cropId;              // Unique identifier
    public string cropName;            // Display name
    public int growthStages;           // Number of stages
    public float hoursPerStage;        // Hours required per stage
    public int waterNeeded;            // Water requirement
    public int fertilizerNeeded;       // Fertilizer requirement
    public int seedCost;               // Purchase price
    public int harvestYield;           // Crops per harvest
    public int sellPrice;              // Base market price
}
```

## Extension Points

### Adding New Systems
1. Create manager class in `Assets/Scripts/Managers/`
2. Implement singleton pattern (Awake() setup)
3. Add initialization to GameManager.Start()
4. Access via `[System]Manager.Instance`

### Adding New Data Types
1. Create data class in `Assets/Scripts/Data/`
2. Create `[DataType]Container` for JSON serialization
3. Create `[DataType]Database` in Systems
4. Integrate with GameData for saving

### Adding New Mechanics
1. Identify which manager owns the mechanic
2. Add methods to manager class
3. Call from GameController or UI
4. Update UIManager to display results

## Performance Characteristics

| Operation | Complexity | Notes |
|-----------|----------|-------|
| PlantCrop | O(1) | List append + cost check |
| HarvestPlot | O(1) | Direct list access + yield calc |
| WaterPlot | O(1) | Direct property update |
| UpdateAllPlots | O(n) | Iterates all plots, n ≈ 50 |
| SaveGame | O(n) | JSON serialization, saves once/day |
| LoadGame | O(n) | JSON deserialization at startup |
| GetWeatherEffect | O(1) | Switch statement |
| UpdateMarketPrices | O(m) | Iterates crops, m ≈ 15 |

**Typical frame time**: < 1ms update cost
**Save file size**: ~2-5KB JSON

## Concurrency Notes

- No threading/async operations
- All game updates run on main Unity thread
- JSON I/O blocks briefly (not ideal for mobile)
- Future: Use async file I/O for large saves

## Known Technical Debt

1. **UI Framework**: Using basic TextMeshPro, should use MVVM pattern
2. **Physics**: No actual physics, could add terrain collider
3. **Animations**: No crop growth visuals, placeholder system
4. **Sound**: Framework ready, no audio implementation
5. **Animals**: Full data structure ready, gameplay incomplete
6. **Diseases**: Detection system ready, no cure mechanics

## Future Architecture Improvements

1. **Event System**: Replace singleton dependencies with events
2. **Command Pattern**: For undo/redo and networking
3. **Object Pooling**: For crop instances at scale
4. **Service Locator**: Replace static Instance access
5. **Dependency Injection**: For easier testing
6. **Data Validation**: Schema validation on JSON load

---

**Last Updated**: 2026-07-16
**Version**: 0.1 MVP
