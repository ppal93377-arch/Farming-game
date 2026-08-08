# Configuration Guide

## Game Settings

### Time Configuration

Located in `TimeManager.cs`:

```csharp
private float hoursPerRealSecond = 0.1f; // Adjust game speed
```

**Values**:
- `0.05` = 1 hour per 20 seconds (slow)
- `0.1` = 1 hour per 10 seconds (default)
- `0.2` = 1 hour per 5 seconds (fast)
- `1.0` = Real-time (very slow for testing)

### Crop Configuration

All crop parameters in `CropDatabase.cs`:

```csharp
private void InitializeDefaultDatabase()
{
    // Format: (cropId, name, seedCost, sellPrice, harvestYield)
    crops.Add(new CropData("wheat", "Wheat", 25, 120, 10));
}
```

**Parameters**:
| Parameter | Range | Notes |
|-----------|-------|-------|
| seedCost | 20-100 | Player cost to plant |
| sellPrice | 100-500 | Market sell value |
| harvestYield | 4-20 | Quantity per harvest |
| growthStages | 3-6 | Number of growth stages |
| hoursPerStage | 5-30 | Hours per growth stage |
| waterNeeded | 3-8 | Water requirement |

### Economy Configuration

In `EconomyManager.cs`:

```csharp
public float GetWeatherEffect(string cropName)
{
    switch (currentWeather)
    {
        case WeatherType.Sunny: return 1.2f;    // +20% growth
        case WeatherType.Rain: return 0.8f;     // -20% growth
        // Adjust multipliers as needed
    }
}
```

### Weather Configuration

In `WeatherManager.cs`:

```csharp
private float weatherChangeInterval = 300f; // Seconds between changes
```

**Adjust**:
- Lower interval = more frequent weather changes
- Higher interval = stable weather longer

### Player Starting Resources

In `GameManager.cs` → `InitializeDefaultGame()`:

```csharp
private void InitializeDefaultGame()
{
    gameData.coins = 1000;        // Starting coins
    gameData.gems = 100;          // Starting gems
    gameData.currentDay = 1;
    gameData.currentHour = 6;
    gameData.currentSeason = "Spring";
    gameData.farmLand = 10f;      // Starting plots
}
```

## Performance Settings

### Farm Plot Count

In `FarmManager.cs`:

```csharp
public int maxPlots = 50;  // Maximum farm plots
```

**Guidelines**:
- 10-20 plots: Mobile friendly
- 30-50 plots: Desktop, medium performance
- 50+ plots: High-end PC only

### Update Frequency

For optimizing performance:

```csharp
// In FarmManager.cs - Crop.Update()
public void Update(float deltaTime)
{
    hoursGrown += deltaTime * 0.1f;  // Adjust multiplier
    // Higher value = faster growth, more CPU usage
}
```

## Save System Configuration

### Save Location

Configured in `SaveSystem.cs`:

```csharp
savePath = Application.persistentDataPath + "/game_save.json";
```

**Platform-specific paths**:
- Windows PC: `C:\Users\[User]\AppData\LocalLow\DefaultCompany\FarmingGame\`
- Android: Internal app storage
- Mac: `~/Library/Application Support/unity.DefaultCompany.FarmingGame/`

### Save Frequency

Current: Once per day (game time)

To change, edit `TimeManager.cs`:

```csharp
private void AdvanceDay()
{
    gameDay++;
    GameManager.Instance.SaveGame();  // Auto-save daily
    // Or: Change to SaveGame() in other methods
}
```

## UI Configuration

### HUD Display

In `UIManager.cs`, modify text elements:

```csharp
[SerializeField] private TextMeshProUGUI coinsText;
[SerializeField] private TextMeshProUGUI gemsText;
[SerializeField] private TextMeshProUGUI dayText;
```

Assign in Inspector to GameHUD Canvas.

### Font Settings

Create custom TextMeshPro fonts:
1. Prepare TrueType font file
2. Import to `Assets/Materials/Fonts/`
3. Generate Font Asset in TextMeshPro
4. Assign to text elements

## Animal Configuration

### Animal Parameters

In `AnimalData.cs`:

```csharp
public int purchaseCost = 500;      // Purchase price
public int dailyFoodCost = 10;      // Maintenance cost
public int productSellPrice = 50;   // Product value
public float reproductionChance = 0.1f;  // Breeding chance
```

### Animal Database

Create `AnimalDatabase.cs`:

```csharp
private void InitializeDefaultDatabase()
{
    animals.Add(new AnimalData(
        "cow", "Cow", 500, "Milk", 50
    ));
}
```

## Equipment Configuration

### Equipment Bonuses

In `EquipmentData.cs`:

```csharp
public float efficiency = 1.0f;  // Multiplier
// 1.0 = no bonus
// 1.2 = 20% improvement
// 1.5 = 50% improvement
```

## Database Backup

### Manual Backup

Copy save files to backup location:

```
game_save.json → game_save_backup.json
crops_database.json → crops_database_backup.json
```

### Auto-Backup on Update

In `SaveSystem.cs`:

```csharp
public void SaveGameData(GameData data)
{
    // Create backup
    if (File.Exists(savePath))
        File.Copy(savePath, savePath + ".bak", true);
    
    // Save new data
    File.WriteAllText(savePath, json);
}
```

## Difficulty Presets

### Easy Mode

```csharp
// More coins, cheaper crops, faster growth
gameData.coins = 5000;
cropData.seedCost *= 0.5f;
crop.hoursPerStage = 5f;
```

### Normal Mode (Default)

Current settings as-is.

### Hard Mode

```csharp
// Fewer coins, expensive crops, slower growth
gameData.coins = 500;
cropData.seedCost *= 1.5f;
crop.hoursPerStage = 20f;
gameData.farmLand = 5f;
```

## Debug Configuration

### Enable Debug Logging

Add to `GameManager.cs`:

```csharp
#define ENABLE_DEBUG
#if ENABLE_DEBUG
    Debug.Log($"Coins: {gameData.coins}");
#endif
```

### Performance Profiling

Use Unity Profiler:
1. Window > Analysis > Profiler
2. Monitor CPU, Memory, GC Allocation
3. Check for bottlenecks

### Test Scenarios

### Quick Test Crops List

Add to test planting speed:

```csharp
private void TestAllCrops()
{
    foreach (var crop in cropDatabase.GetAllCrops())
    {
        farmManager.PlantCrop(testPlotIndex++, crop.cropId);
    }
}
```

## Server Configuration (For Future Multiplayer)

### Cloud Save Endpoint

```csharp
// In SaveSystem.cs (future implementation)
private string cloudURL = "https://your-server.com/save";
```

### Login System

```csharp
public class LoginManager : MonoBehaviour
{
    public void LoginWithGameCenter() { }
    public void LoginWithFacebook() { }
    public void LoginWithGoogle() { }
}
```

## Content Moderation

### Age Rating

- ESRB: E (Everyone)
- PEGI: 3
- USK: 0

### Content Notes

No violence, adult themes, or inappropriate content.

## Build Configuration

### PC Build Settings

- Platform: Windows Standalone
- Target Architecture: x64
- Scripting Backend: IL2CPP
- IL2CPP Code Generation: Faster Runtime

### Android Build Settings

- Target SDK: 31+
- Minimum SDK: 24
- Graphics: OpenGL ES 3.0 or Vulkan
- Texture Compression: ETC2, ASTC

### Performance Targets

| Platform | FPS | Memory |
|----------|-----|--------|
| PC       | 60+ | <500MB |
| Android  | 30+ | <300MB |
| iOS      | 30+ | <300MB |

---

For detailed game setup, see **QUICKSTART.md**.
For technical architecture, see **Documentation/ARCHITECTURE.md**.
