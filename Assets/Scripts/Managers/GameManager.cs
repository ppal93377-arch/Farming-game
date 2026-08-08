using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    public GameData gameData;
    private SaveSystem saveSystem;
    private bool isPaused = false;
    private float timescale = 1f;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        saveSystem = GetComponent<SaveSystem>();
        if (saveSystem == null)
            saveSystem = gameObject.AddComponent<SaveSystem>();
        
        LoadGame();
    }
    
    private void Start()
    {
        Time.timeScale = 1f;
    }
    
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = timescale;
    }
    
    public void SetTimeScale(float scale)
    {
        timescale = scale;
        if (!isPaused)
            Time.timeScale = timescale;
    }
    
    public void AddCoins(int amount)
    {
        gameData.coins += amount;
        if (gameData.coins < 0)
            gameData.coins = 0;
    }
    
    public bool TrySpendCoins(int amount)
    {
        if (gameData.coins >= amount)
        {
            gameData.coins -= amount;
            return true;
        }
        return false;
    }
    
    public void SaveGame()
    {
        if (saveSystem != null)
            saveSystem.SaveGameData(gameData);
    }
    
    public void LoadGame()
    {
        if (saveSystem != null)
        {
            gameData = saveSystem.LoadGameData();
            if (gameData == null)
            {
                gameData = new GameData();
                InitializeDefaultGame();
            }
        }
    }
    
    private void InitializeDefaultGame()
    {
        gameData.coins = 1000;
        gameData.gems = 100;
        gameData.currentDay = 1;
        gameData.currentHour = 6;
        gameData.currentSeason = "Spring";
        gameData.farmLand = 10f;
    }
    
    private void OnApplicationQuit()
    {
        SaveGame();
    }
}
