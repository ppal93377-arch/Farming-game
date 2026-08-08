using UnityEngine;

public class GameController : MonoBehaviour
{
    private GameManager gameManager;
    private FarmManager farmManager;
    private WeatherManager weatherManager;
    private TimeManager timeManager;
    
    private void Start()
    {
        gameManager = GameManager.Instance;
        farmManager = FarmManager.Instance;
        weatherManager = WeatherManager.Instance;
        
        timeManager = GetComponent<TimeManager>();
        if (timeManager == null)
            timeManager = gameObject.AddComponent<TimeManager>();
    }
    
    private void Update()
    {
        HandleInput();
        UpdateGame();
    }
    
    private void HandleInput()
    {
        // Keyboard controls for testing
        if (Input.GetKeyDown(KeyCode.P))
        {
            gameManager.PauseGame();
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            gameManager.ResumeGame();
        }
        
        if (Input.GetKeyDown(KeyCode.S))
        {
            gameManager.SaveGame();
            Debug.Log("Game saved");
        }
        
        // Test planting
        if (Input.GetKeyDown(KeyCode.Space))
        {
            farmManager.PlantCrop(0, "wheat");
            Debug.Log("Planted wheat in plot 0");
        }
        
        // Test watering
        if (Input.GetKeyDown(KeyCode.W))
        {
            farmManager.WaterPlot(0);
            Debug.Log("Watered plot 0");
        }
        
        // Test harvesting
        if (Input.GetKeyDown(KeyCode.H))
        {
            int yield = farmManager.HarvestPlot(0);
            Debug.Log("Harvested plot 0, got " + yield + " crops");
        }
    }
    
    private void UpdateGame()
    {
        if (gameManager == null) return;
        
        farmManager.UpdateAllPlots(Time.deltaTime);
    }
}
