using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class EquipmentData
{
    public string equipmentId;
    public string equipmentName;
    public string equipmentType; // "Tool", "Building", "Vehicle"
    public int purchaseCost;
    public int level = 1;
    public float efficiency = 1f;
    public string description;
    
    public EquipmentData() { }
    
    public EquipmentData(string id, string name, string type, int cost)
    {
        this.equipmentId = id;
        this.equipmentName = name;
        this.equipmentType = type;
        this.purchaseCost = cost;
    }
}

[System.Serializable]
public class EquipmentDatabaseContainer
{
    public List<EquipmentData> equipment = new List<EquipmentData>();
}
