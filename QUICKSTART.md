# Quick Start Guide

## 5-Minute Setup

### 1. Open Project in Unity
- Unity 2022 LTS or later
- Open `FarmingGame` folder
- Wait for assets to import

### 2. First Run
1. Open scene: `Assets/Scenes/MainScene`
2. Click Play button (▶)
3. You're in the game!

## Basic Controls

| Action | Key |
|--------|-----|
| Plant Wheat | Space |
| Water Plot | W |
| Harvest Crop | H |
| Pause Game | P |
| Resume Game | R |
| Save Game | S |

## Gameplay Loop

```
1. Start with 1000 coins
2. Plant wheat (Space) - costs 30 coins
3. Water crop (W) - keep watering to prevent wilting
4. Wait ~2-3 minutes for crop to grow
5. Harvest (H) when ready
6. Crops sell for 150 coins
7. Repeat!
```

## First Tasks

- [ ] Plant a crop with Space
- [ ] Water it with W
- [ ] Harvest with H
- [ ] Save with S
- [ ] Check coins increased
- [ ] Open README.md for detailed info

## Keyboard Shortcuts

- **P** = Pause (freezes time)
- **R** = Resume (unfreezes time)
- **S** = Save game (creates backup)
- **Space** = Plant crop in first plot
- **W** = Water first plot
- **H** = Harvest first plot

## Debugging

### Check Save Files
- Location: `[Your Documents]/PlayerPrefs` folder
- Or: `C:\Users\[YourName]\AppData\LocalLow\DefaultCompany\FarmingGame\`

### Watch Console
- Window > General > Console
- Shows planting, harvesting, save events

### Test Different Crops
Edit `GameController.cs`:
```csharp
// Change line in HandleInput():
farmManager.PlantCrop(0, "corn");  // Plant corn instead
```

## Game Mechanics Explained

### Growth Stages
- Crops have 4 growth stages
- Each stage takes ~12 hours of game time
- Total growth: ~48 hours = ~4 minutes real time

### Water System
- Crops need 5 units of water per stage
- Watering once fills the tank
- Without water, crop wilts in 24 hours

### Market Economics
- Plant more crops = more supply = lower prices
- Prices recover over time
- Base prices: 100-500 coins per crop

### Weather Effects
- Affects crop growth speed
- Sunny weather = +20% growth
- Storms = -50% growth

## Troubleshooting

### Game won't start
- Check Unity version (2022+)
- Make sure TextMesh Pro is imported
- Reset project: Delete Library folder

### Crops not growing
- Make sure you're watering
- Check game time is advancing (watch Hour counter)
- Press P to unpause if paused

### Can't plant crops
- Not enough coins? (Crops cost 30-100 coins)
- Plot already has crop? (Clear it first)

### Save not working
- Check `[persistentDataPath]` folder exists
- Verify file permissions
- Try clicking Save (S) manually

## Next Steps

1. **Read Documentation**
   - `README.md` - Full feature list
   - `ARCHITECTURE.md` - Technical overview
   - `EXTENDING.md` - How to add content

2. **Extend the Game**
   - Add new crops (edit CropDatabase)
   - Add new weather types
   - Create animal farming
   - Build economy system

3. **Create Visuals**
   - Import 3D models for crops
   - Create terrain
   - Add UI layouts
   - Design farm buildings

4. **Test & Optimize**
   - Run on different hardware
   - Profile performance
   - Add more content
   - Polish gameplay

## Quick Tips

- 💰 **Get Rich Fast**: Plant corn (high price, 200 coins)
- ⏱️ **Speed Up Time**: Buy a tractor (increases yield)
- 🌱 **Always Water**: Crops die without water
- 📱 **Save Often**: Press S before closing
- 🎮 **Try All Crops**: Each has different growth speed

## Need Help?

- See `README.md` for complete features
- Check `Documentation/ARCHITECTURE.md` for system design
- Read `Documentation/EXTENDING.md` for adding features
- Check console for debug messages

---

**Happy Farming!** 🚜
