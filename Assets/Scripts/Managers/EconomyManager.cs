using UnityEngine;
using System.Collections.Generic;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }
    
    private Dictionary<string, CropPrice> cropPrices = new Dictionary<string, CropPrice>();
    private CropDatabase cropDatabase;
    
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
        cropDatabase = FindObjectOfType<CropDatabase>();
        InitializePrices();
    }
    
    private void InitializePrices()
    {
        // Initialize market prices for all crops
        foreach (var crop in cropDatabase.GetAllCrops())
        {
            if (!cropPrices.ContainsKey(crop.cropId))
            {
                cropPrices[crop.cropId] = new CropPrice
                {
                    cropId = crop.cropId,
                    basePrice = crop.sellPrice,
                    currentPrice = crop.sellPrice,
                    demandLevel = 1.0f
                };
            }
        }
    }
    
    public int GetCurrentPrice(string cropId)
    {
        if (cropPrices.ContainsKey(cropId))
            return (int)(cropPrices[cropId].currentPrice * cropPrices[cropId].demandLevel);
        return 100; // Default price
    }
    
    public int SellCrop(string cropId, int quantity)
    {
        int price = GetCurrentPrice(cropId);
        int totalValue = price * quantity;
        
        GameManager.Instance.AddCoins(totalValue);
        ReduceDemand(cropId); // More supply = lower demand
        
        return totalValue;
    }
    
    private void ReduceDemand(string cropId)
    {
        if (cropPrices.ContainsKey(cropId))
        {
            cropPrices[cropId].demandLevel *= 0.95f; // Reduce demand when sold
            if (cropPrices[cropId].demandLevel < 0.5f)
                cropPrices[cropId].demandLevel = 0.5f;
        }
    }
    
    public void UpdateMarketPrices()
    {
        // Randomly fluctuate prices
        foreach (var kvp in cropPrices)
        {
            float fluctuation = Random.Range(0.9f, 1.1f);
            kvp.Value.demandLevel *= fluctuation;
            kvp.Value.demandLevel = Mathf.Clamp(kvp.Value.demandLevel, 0.5f, 2.0f);
        }
    }
}

public class CropPrice
{
    public string cropId;
    public int basePrice;
    public float currentPrice;
    public float demandLevel;
    public int supply;
}
