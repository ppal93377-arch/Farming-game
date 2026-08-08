using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class AnimalData
{
    public string animalId;
    public string animalName;
    public int purchaseCost = 500;
    public int dailyFoodCost = 10;
    public int productYield = 1;
    public string productName;
    public int productSellPrice = 50;
    public float reproductionChance = 0.1f;
    public int healthMax = 100;
    public int happinessMax = 100;
    
    public AnimalData() { }
    
    public AnimalData(string id, string name, int cost, string product, int productPrice)
    {
        this.animalId = id;
        this.animalName = name;
        this.purchaseCost = cost;
        this.productName = product;
        this.productSellPrice = productPrice;
    }
}

[System.Serializable]
public class AnimalDatabaseContainer
{
    public List<AnimalData> animals = new List<AnimalData>();
}
