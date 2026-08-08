using UnityEngine;
using System.Collections.Generic;

public class FarmManager : MonoBehaviour
{
    public static FarmManager Instance { get; private set; }
    
    public List<FarmPlot> farmPlots = new List<FarmPlot>();
    public int maxPlots = 50;
    public float plotSize = 1f;
    
    private CropDatabase cropDatabase;
    private GameManager gameManager;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    private void Start()
    {
        gameManager = GameManager.Instance;
        cropDatabase = GetComponent<CropDatabase>();
        if (cropDatabase == null)
            cropDatabase = gameObject.AddComponent<CropDatabase>();
        
        InitializeDefaultPlots();
    }
    
    private void InitializeDefaultPlots()
    {
        for (int i = 0; i < 9; i++)
        {
            FarmPlot plot = new FarmPlot();
            plot.plotId = i;
            farmPlots.Add(plot);
        }
    }
    
    public bool PlantCrop(int plotId, string cropId)
    {
        if (plotId < 0 || plotId >= farmPlots.Count)
            return false;
        
        FarmPlot plot = farmPlots[plotId];
        if (plot.currentCrop != null)
            return false;
        
        CropData cropData = cropDatabase.GetCropData(cropId);
        if (cropData == null)
            return false;
        
        if (!gameManager.TrySpendCoins(cropData.seedCost))
            return false;
        
        plot.currentCrop = new Crop(cropData);
        return true;
    }
    
    public bool WaterPlot(int plotId)
    {
        if (plotId < 0 || plotId >= farmPlots.Count)
            return false;
        
        FarmPlot plot = farmPlots[plotId];
        if (plot.currentCrop == null)
            return false;
        
        plot.currentCrop.WaterCrop();
        return true;
    }
    
    public bool FertilizePlot(int plotId)
    {
        if (plotId < 0 || plotId >= farmPlots.Count)
            return false;
        
        FarmPlot plot = farmPlots[plotId];
        if (plot.currentCrop == null)
            return false;
        
        plot.currentCrop.ApplyFertilizer();
        return true;
    }
    
    public int HarvestPlot(int plotId)
    {
        if (plotId < 0 || plotId >= farmPlots.Count)
            return 0;
        
        FarmPlot plot = farmPlots[plotId];
        if (plot.currentCrop == null || !plot.currentCrop.IsReadyForHarvest())
            return 0;
        
        int yield = plot.currentCrop.Harvest();
        plot.currentCrop = null;
        return yield;
    }
    
    public void UpdateAllPlots(float deltaTime)
    {
        foreach (FarmPlot plot in farmPlots)
        {
            if (plot.currentCrop != null)
                plot.currentCrop.Update(deltaTime);
        }
    }
}

public class FarmPlot
{
    public int plotId;
    public Crop currentCrop;
    public bool isOwned = true;
}

public class Crop
{
    public CropData cropData;
    public int currentStage = 0;
    public float hoursGrown = 0f;
    public int waterLevel = 0;
    public int fertilizerLevel = 0;
    public bool isDiseased = false;
    public float stageCompletionPercent = 0f;
    
    public Crop(CropData data)
    {
        this.cropData = data;
    }
    
    public void Update(float deltaTime)
    {
        if (isDiseased)
            return;
        
        hoursGrown += deltaTime * 0.1f; // Accelerated time for testing
        
        float requiredHours = cropData.hoursPerStage;
        stageCompletionPercent = (hoursGrown % requiredHours) / requiredHours;
        
        currentStage = Mathf.Min((int)(hoursGrown / requiredHours), cropData.growthStages);
        
        // Crop dies if not watered
        if (waterLevel <= 0)
            isDiseased = true;
        else
            waterLevel--;
    }
    
    public void WaterCrop()
    {
        waterLevel = cropData.waterNeeded;
    }
    
    public void ApplyFertilizer()
    {
        fertilizerLevel = Mathf.Min(fertilizerLevel + 1, cropData.fertilizerNeeded);
    }
    
    public bool IsReadyForHarvest()
    {
        return currentStage >= cropData.growthStages;
    }
    
    public int Harvest()
    {
        if (!IsReadyForHarvest())
            return 0;
        return cropData.harvestYield;
    }
}
