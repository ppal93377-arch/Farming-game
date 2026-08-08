using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class GameData
{
    public int coins = 1000;
    public int gems = 100;
    public int currentDay = 1;
    public int currentHour = 6;
    public string currentSeason = "Spring";
    public float farmLand = 10f;
    public List<PlotData> plots = new List<PlotData>();
    public List<AnimalInstanceData> animals = new List<AnimalInstanceData>();
    public Dictionary<string, int> inventory = new Dictionary<string, int>();
    public List<EquipmentData> equipment = new List<EquipmentData>();
}

[System.Serializable]
public class PlotData
{
    public int plotId;
    public string cropId;
    public int currentStage = 0;
    public float hoursGrowth = 0f;
    public int waterLevel = 0;
    public int fertilizerLevel = 0;
    public bool isDiseased = false;
    public string diseaseType;
    public int daysUntilHarvest = 0;
}

[System.Serializable]
public class AnimalInstanceData
{
    public string animalId;
    public int animalInstanceId;
    public string animalName;
    public int health = 100;
    public int happiness = 100;
    public int daysOld = 0;
    public int foodLevel = 100;
    public bool isReadyForProduct = false;
    public int daysUntilProduct = 0;
}
