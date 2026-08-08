using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }
    
    public int gameHour = 6;
    public int gameDay = 1;
    public string gameSeason = "Spring";
    
    private float hoursPerRealSecond = 0.1f; // 1 hour = 10 seconds in real time
    private float hourTimer = 0f;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    private void Update()
    {
        hourTimer += Time.deltaTime * hoursPerRealSecond;
        
        if (hourTimer >= 1f)
        {
            AdvanceHour();
            hourTimer -= 1f;
        }
    }
    
    private void AdvanceHour()
    {
        gameHour++;
        
        if (gameHour >= 24)
        {
            gameHour = 0;
            AdvanceDay();
        }
    }
    
    private void AdvanceDay()
    {
        gameDay++;
        
        if (gameDay > 30)
        {
            gameDay = 1;
            AdvanceSeason();
        }
        
        // Daily events
        EconomyManager.Instance.UpdateMarketPrices();
        GameManager.Instance.SaveGame();
    }
    
    private void AdvanceSeason()
    {
        switch (gameSeason)
        {
            case "Spring":
                gameSeason = "Summer";
                break;
            case "Summer":
                gameSeason = "Fall";
                break;
            case "Fall":
                gameSeason = "Winter";
                break;
            case "Winter":
                gameSeason = "Spring";
                break;
        }
    }
    
    public void SetGameSpeed(float speed)
    {
        hoursPerRealSecond = speed;
    }
}
