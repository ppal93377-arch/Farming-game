# How to Extend the Farming Game

## Adding New Crops

### Method 1: Add to Database (Recommended)

Edit `Assets/Scripts/Systems/CropDatabase.cs` in the `InitializeDefaultDatabase()` method:

```csharp
// Add this line in InitializeDefaultDatabase()
crops.Add(new CropData("barley", "Barley", 32, 160, 9));
// Parameters: cropId, cropName, seedCost, sellPrice, harvestYield
```

The crop will immediately be available for planting!

### Crop Parameters Explained

```csharp
new CropData(
    "barley",           // Unique ID (use lowercase, no spaces)
    "Barley",          // Display name
    32,                // Seed cost in coins
    160,               // Sell price in coins
    9                  // Harvest yield (quantity)
)
```

Optional crop properties you can set:
```csharp
public int growthStages = 4;           // Number of growth stages
public float hoursPerStage = 12f;      // Hours per stage (game hours)
public int waterNeeded = 5;            // Water units required
public int fertilizerNeeded = 2;       // Fertilizer units required
public float diseaseChance = 0.1f;     // Disease probability (0-1)
public List<string> compatibleSeasons; // Seasons when crop grows well
```

### Example: Add Coffee (Already Included)

```csharp
var coffee = new CropData("coffee", "Coffee", 100, 500, 4);
coffee.growthStages = 5;          // Slow growing
coffee.hoursPerStage = 20f;       // Longer per stage
coffee.waterNeeded = 4;           // Drought resistant
coffee.sellPrice = 500;           // High value
crops.Add(coffee);
```

---

## Adding New Weather Types

### Step 1: Add to Enum

Edit `Assets/Scripts/Managers/WeatherManager.cs`:

```csharp
public enum WeatherType
{
    Sunny,
    Cloudy,
    Rain,
    Storm,
    Fog,
    Heatwave,
    Snow,
    Blizzard    // NEW
}
```

### Step 2: Define Weather Conditions

In the `UpdateWeatherConditions()` method:

```csharp
case WeatherType.Blizzard:
    temperature = -15f;    // Very cold
    humidity = 85f;        // High moisture
    windSpeed = 40f;       // Very windy
    break;
```

### Step 3: Define Growth Effect

In the `GetWeatherEffect()` method:

```csharp
case WeatherType.Blizzard:
    return 0.2f;  // Only 20% growth rate
```

---

## Adding New Animals

### Step 1: Create Data Class

```csharp
// Already defined in Assets/Scripts/Data/AnimalData.cs
public class AnimalData
{
    public string animalId;
    public string animalName;
    public int purchaseCost;
    public int dailyFoodCost;
    public string productName;        // "Milk", "Eggs", etc.
    public int productSellPrice;
    public float reproductionChance;
}
```

### Step 2: Initialize in Database

Create `Assets/Scripts/Systems/AnimalDatabase.cs`:

```csharp
public class AnimalDatabase : MonoBehaviour
{
    private List<AnimalData> animals = new List<AnimalData>();
    
    private void InitializeDefaultDatabase()
    {
        animals.Add(new AnimalData("cow", "Cow", 500, 10, "Milk", 50));
        animals.Add(new AnimalData("chicken", "Chicken", 100, 3, "Eggs", 20));
        animals.Add(new AnimalData("goat", "Goat", 300, 8, "Cheese", 45));
        // Add more...
    }
    
    public AnimalData GetAnimalData(string animalId)
    {
        return animals.Find(a => a.animalId == animalId);
    }
}
```

### Step 3: Create Animal Manager

Create `Assets/Scripts/Managers/AnimalManager.cs`:

```csharp
public class AnimalManager : MonoBehaviour
{
    public static AnimalManager Instance { get; private set; }
    
    public List<Animal> farm_animals = new List<Animal>();
    private AnimalDatabase animalDatabase;
    
    public void BuyAnimal(string animalId)
    {
        AnimalData data = animalDatabase.GetAnimalData(animalId);
        if (GameManager.Instance.TrySpendCoins(data.purchaseCost))
        {
            Animal animal = new Animal(data);
            farm_animals.Add(animal);
        }
    }
    
    public void UpdateAllAnimals(float deltaTime)
    {
        foreach (var animal in farm_animals)
            animal.Update(deltaTime);
    }
}

public class Animal
{
    public AnimalData data;
    public int health = 100;
    public int happiness = 100;
    public int foodLevel = 100;
    public bool isReadyForProduct = false;
    
    public Animal(AnimalData data)
    {
        this.data = data;
    }
    
    public void Update(float deltaTime)
    {
        // Decrease food level
        foodLevel--;
        
        // Die if starving
        if (foodLevel <= 0)
            health -= 10;
        
        // Produce items when happy
        if (happiness > 80 && foodLevel > 50)
            isReadyForProduct = true;
    }
    
    public int CollectProduct()
    {
        if (!isReadyForProduct) return 0;
        isReadyForProduct = false;
        return data.productSellPrice;
    }
}
```

### Step 4: Feed and Care for Animals

```csharp
public void FeedAnimal(Animal animal)
{
    GameManager.Instance.TrySpendCoins(animal.data.dailyFoodCost);
    animal.foodLevel = 100;
}

public void PetAnimal(Animal animal)
{
    animal.happiness = Mathf.Min(animal.happiness + 10, 100);
}
```

---

## Adding Equipment and Buildings

### Step 1: Equipment Types

```csharp
// In Assets/Scripts/Data/EquipmentData.cs
public class EquipmentData
{
    public string equipmentId;
    public string equipmentName;
    public string equipmentType;    // "Tool", "Building", "Vehicle"
    public int purchaseCost;
    public float efficiency = 1.0f; // Growth/speed multiplier
    public string description;
}
```

### Step 2: Create Equipment Manager

```csharp
public class EquipmentManager : MonoBehaviour
{
    public List<EquipmentData> ownedEquipment = new List<EquipmentData>();
    
    public void BuyEquipment(string equipmentId)
    {
        EquipmentData data = GetEquipmentData(equipmentId);
        if (GameManager.Instance.TrySpendCoins(data.purchaseCost))
        {
            ownedEquipment.Add(data);
        }
    }
    
    public float GetEfficiencyBonus()
    {
        float totalBonus = 1.0f;
        foreach (var equipment in ownedEquipment)
            totalBonus *= equipment.efficiency;
        return totalBonus;
    }
}
```

### Step 3: Apply Equipment Bonuses

In `FarmManager.cs`:

```csharp
public int HarvestPlot(int plotId)
{
    // ... existing code ...
    int yield = plot.currentCrop.Harvest();
    
    // Apply equipment bonus
    float bonus = EquipmentManager.Instance.GetEfficiencyBonus();
    yield = (int)(yield * bonus);
    
    plot.currentCrop = null;
    return yield;
}
```

---

## Adding Game Mechanics

### Example: Implement Disease System

```csharp
// In Crop.cs
public class Crop
{
    public string diseaseType;
    public float diseaseProgress = 0f;
    
    public void Update(float deltaTime)
    {
        // ... existing code ...
        
        // Disease spreads if untreated
        if (isDiseased)
        {
            diseaseProgress += deltaTime;
            
            if (diseaseProgress > 48f)  // 2 game days
                Death(); // Crop dies
        }
    }
    
    public void SprayPesticide()
    {
        isDiseased = false;
        diseaseProgress = 0f;
    }
}
```

### Example: Implement Irrigation

```csharp
public class IrrigationSystem
{
    public bool isAutomatic = false;
    public int waterCapacity = 100;
    public int currentWater = 0;
    
    public void WaterPlots(List<FarmPlot> plots)
    {
        if (isAutomatic && currentWater > 0)
        {
            foreach (var plot in plots)
            {
                if (plot.currentCrop != null)
                {
                    plot.currentCrop.WaterCrop();
                    currentWater--;
                }
            }
        }
    }
}
```

---

## Adding UI Elements

### Example: Add Shop Menu

```csharp
// In Assets/Scripts/UI/ShopUI.cs
public class ShopUI : MonoBehaviour
{
    [SerializeField] private Transform cropButtonContainer;
    [SerializeField] private ShopButtonPrefab buttonPrefab;
    
    private void ShowShop()
    {
        foreach (var crop in CropDatabase.Instance.GetAllCrops())
        {
            var button = Instantiate(buttonPrefab, cropButtonContainer);
            button.SetCrop(crop);
            button.OnPurchase += () => BuyCrop(crop.cropId);
        }
    }
    
    private void BuyCrop(string cropId)
    {
        FarmManager.Instance.PlantCrop(GetFirstEmptyPlot(), cropId);
    }
}
```

---

## Adding Seasons and Season-Specific Mechanics

```csharp
// In TimeManager.cs
public bool IsCropSuitableForSeason(CropData crop)
{
    if (crop.compatibleSeasons == null || crop.compatibleSeasons.Count == 0)
        return true; // Always compatible if not specified
    
    return crop.compatibleSeasons.Contains(gameSeason);
}

// In FarmManager.cs
public bool PlantCrop(int plotId, string cropId)
{
    CropData cropData = cropDatabase.GetCropData(cropId);
    
    // Check season compatibility
    if (!TimeManager.Instance.IsCropSuitableForSeason(cropData))
    {
        Debug.LogWarning($"{cropData.cropName} cannot be planted in {TimeManager.Instance.gameSeason}");
        return false;
    }
    
    // ... rest of planting logic
}
```

---

## Testing Your Extensions

### Quick Test Script

```csharp
// Add to GameController.cs for testing
private void TestNewCrop()
{
    // Test planting
    if (Input.GetKeyDown(KeyCode.T))
    {
        bool success = farmManager.PlantCrop(0, "barley");  // Test your new crop
        Debug.Log($"Plant barley: {success}");
    }
}
```

### Test Checklist

- [ ] New crop appears in database
- [ ] Can plant new crop
- [ ] Crop grows through stages
- [ ] Can harvest and get coins
- [ ] Price matches configuration
- [ ] Weather affects growth
- [ ] Save/load preserves crop state

---

## Performance Tips

1. **Use Object Pooling** for many crops/animals
2. **Cache References** to managers
3. **Use Lists**, not Dictionaries, for small datasets
4. **Minimize JSON I/O** - only save on scene transition
5. **Batch Updates** - update all crops in one loop

---

## Common Patterns

### Singleton Access
```csharp
GameManager.Instance.AddCoins(100);
```

### List Updates
```csharp
plots.FindAll(p => p.currentCrop != null)
    .ForEach(p => p.currentCrop.Update(deltaTime));
```

### Data-Driven Logic
```csharp
float growthRate = crop.data.hoursPerStage;
float currentProgress = crop.hoursGrown / growthRate;
```

### Event-Driven Updates
```csharp
// Future: Replace with event system
public delegate void OnCropHarvestedDelegate(string cropId, int yield);
public static event OnCropHarvestedDelegate OnCropHarvested;
```

---

## Next Steps

1. **Terrain**: Create 3D farm visualization with TerrainCollider
2. **Animations**: Animate crop growth stages
3. **Sound**: Add weather, harvest, and UI sounds
4. **Particle Effects**: Rain, snow, disease indicators
5. **Advanced AI**: Smart plant placement, crop rotation
6. **Multiplayer**: Server sync, trading between players

---

**Need Help?** Check `ARCHITECTURE.md` for system overview or `README.md` for gameplay details.
