using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class CropDatabase : MonoBehaviour
{
    private List<CropData> crops = new List<CropData>();
    private string databasePath;
    
    private void Awake()
    {
        databasePath = Application.persistentDataPath + "/crops_database.json";
        LoadDatabase();
    }
    
    private void LoadDatabase()
    {
        if (File.Exists(databasePath))
        {
            try
            {
                string json = File.ReadAllText(databasePath);
                CropDatabaseContainer container = JsonUtility.FromJson<CropDatabaseContainer>(json);
                crops = container.crops;
            }
            catch
            {
                InitializeDefaultDatabase();
            }
        }
        else
        {
            InitializeDefaultDatabase();
        }
    }
    
    private void InitializeDefaultDatabase()
    {
        crops.Clear();
        
        crops.Add(new CropData("rice", "Rice", 30, 150, 8));
        crops.Add(new CropData("wheat", "Wheat", 25, 120, 10));
        crops.Add(new CropData("corn", "Corn", 40, 200, 12));
        crops.Add(new CropData("tomato", "Tomato", 35, 180, 15));
        crops.Add(new CropData("potato", "Potato", 20, 100, 20));
        crops.Add(new CropData("onion", "Onion", 22, 110, 18));
        crops.Add(new CropData("carrot", "Carrot", 28, 140, 16));
        crops.Add(new CropData("chili", "Chili", 45, 250, 10));
        crops.Add(new CropData("cotton", "Cotton", 50, 300, 5));
        crops.Add(new CropData("sugarcane", "Sugarcane", 60, 350, 8));
        crops.Add(new CropData("strawberry", "Strawberry", 55, 320, 12));
        crops.Add(new CropData("watermelon", "Watermelon", 80, 400, 6));
        crops.Add(new CropData("pumpkin", "Pumpkin", 70, 350, 8));
        crops.Add(new CropData("coffee", "Coffee", 100, 500, 4));
        crops.Add(new CropData("tea", "Tea", 90, 450, 5));
        
        SaveDatabase();
    }
    
    public CropData GetCropData(string cropId)
    {
        foreach (var crop in crops)
        {
            if (crop.cropId == cropId)
                return crop;
        }
        return null;
    }
    
    public List<CropData> GetAllCrops()
    {
        return new List<CropData>(crops);
    }
    
    private void SaveDatabase()
    {
        try
        {
            CropDatabaseContainer container = new CropDatabaseContainer { crops = crops };
            string json = JsonUtility.ToJson(container, true);
            File.WriteAllText(databasePath, json);
        }
        catch
        {
            Debug.LogError("Failed to save crop database");
        }
    }
}
