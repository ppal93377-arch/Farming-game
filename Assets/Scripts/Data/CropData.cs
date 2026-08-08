using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CropData
{
    public string cropId;
    public string cropName;
    public int growthStages = 4;
    public float hoursPerStage = 12f;
    public int waterNeeded = 5;
    public int fertilizerNeeded = 2;
    public int seedCost = 50;
    public int harvestYield = 10;
    public int sellPrice = 100;
    public float diseaseChance = 0.1f;
    public List<string> compatibleSeasons = new List<string> { "Spring", "Summer", "Fall", "Winter" };
    
    public CropData() { }
    
    public CropData(string id, string name, int seedCost, int sellPrice, int yield)
    {
        this.cropId = id;
        this.cropName = name;
        this.seedCost = seedCost;
        this.sellPrice = sellPrice;
        this.harvestYield = yield;
    }
}

[System.Serializable]
public class CropDatabaseContainer
{
    public List<CropData> crops = new List<CropData>();
}
