using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
    private string savePath;
    
    private void Awake()
    {
        savePath = Application.persistentDataPath + "/game_save.json";
    }
    
    public void SaveGameData(GameData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);
            Debug.Log("Game saved: " + savePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Save failed: " + e.Message);
        }
    }
    
    public GameData LoadGameData()
    {
        try
        {
            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);
                GameData data = JsonUtility.FromJson<GameData>(json);
                Debug.Log("Game loaded: " + savePath);
                return data;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Load failed: " + e.Message);
        }
        return null;
    }
    
    public void DeleteSaveFile()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Save file deleted");
        }
    }
}
