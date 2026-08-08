# Farming Game MVP - Development Guide

## Project Overview
Complete farming simulation game MVP with modular architecture for easy extension.

## Architecture Principles

### 1. Singleton Managers
All core systems use singleton pattern:
```csharp
public static GameManager Instance { get; private set; }
```

Access anywhere with: `GameManager.Instance`

### 2. Data-Driven Design
- Crop/Animal/Equipment data defined in CropDatabase
- JSON serialization for saves and configurations
- Easy to add new crops/animals without code changes

### 3. Loose Coupling
- Managers communicate through static Instance references
- Systems are independent and replaceable
- Weather effects applied through multipliers, not direct modification

## File Organization

```
Assets/Scripts/
├── Managers/       # Core game logic (GameManager, FarmManager, etc.)
├── Systems/        # Supporting systems (CropDatabase, etc.)
├── UI/            # User interface
├── Player/        # Player input and control
└── Data/          # Data structures and serialization
```

## Core Systems

### GameManager
- Entry point for all game state
- Manages coins, gems, resources
- Handles pause/resume
- Orchestrates save/load

### FarmManager
- Plot management (planting, watering, harvesting)
- Crop instance creation and updates
- Yield calculation
- Integration with economy

### WeatherManager
- Daily weather generation
- Growth multiplier application
- Temperature/humidity tracking

### EconomyManager
- Market prices for all crops
- Supply/demand simulation
- Coin transactions

### TimeManager
- Game clock (hours, days, seasons)
- Event scheduling
- Season transitions

## Adding Features

### New Crop Type
1. Add to `CropDatabase.InitializeDefaultDatabase()`
2. Define: name, seed cost, sell price, yield, growth stages
3. Done! Available in game immediately

### New Weather Type
1. Add enum to `WeatherManager.WeatherType`
2. Define conditions in `UpdateWeatherConditions()`
3. Set growth multiplier in `GetWeatherEffect()`

### New Building/Equipment
1. Create EquipmentData entry
2. Add to EquipmentManager (to be implemented)
3. Define purchase costs and efficiency bonuses

### New Animal Type
1. Use AnimalData structure
2. Implement behavior in AnimalManager
3. Define products and breeding mechanics

## Common Tasks

### Increase Crop Prices
Edit `CropDatabase` crop initialization - adjust `new CropData()` parameters

### Change Game Speed
Call `TimeManager.SetGameSpeed(1.5f)` for 1.5x speed

### Debug Crop Growth
Enable in `Crop.Update()` - log `currentStage` and `hoursGrown`

### Test Economy
Check `EconomyManager.GetCurrentPrice(cropId)` in console

## Extending UI

Current UI is minimal placeholder. To enhance:
1. Create Canvas in scene
2. Add TextMeshPro text elements
3. Reference in UIManager public fields
4. Update in `UpdateHUD()` method

## Testing Workflow

```
1. Plant crop (Space)
2. Water multiple times (W)
3. Wait for growth (~2 min)
4. Harvest (H)
5. Check coins increased
6. Save game (S)
```

## Performance Considerations

- Crop updates: simplified timestep (0.1x actual time)
- No physics: terrain-based collision
- JSON saves: lightweight compared to binary
- List updates: O(n) acceptable for ~50 plots

## Important Notes

- `DontDestroyOnLoad()` on managers for scene transitions
- Always null-check `FindObjectOfType<>()` calls
- Use `Application.persistentDataPath` for cross-platform saves
- TimeScale changes affect Update() but not coroutines

## Debugging

Enable logging:
- GameManager: Save/load operations
- FarmManager: Planting, harvesting, growth
- WeatherManager: Weather changes
- EconomyManager: Price updates
- TimeManager: Time progression

Check `[Application.persistentDataPath]` for save files.

## Related Documentation

See full README.md for:
- Complete feature list
- Gameplay mechanics
- Project structure
- Installation instructions
- Controls reference
