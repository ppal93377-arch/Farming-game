using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI gemsText;
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private TextMeshProUGUI weatherText;
    [SerializeField] private TextMeshProUGUI temperatureText;
    [SerializeField] private Image weatherIcon;
    [SerializeField] private CanvasGroup gameHUD;
    
    private GameManager gameManager;
    private WeatherManager weatherManager;
    private GameController gameController;
    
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
        gameManager = GameManager.Instance;
        weatherManager = WeatherManager.Instance;
        gameController = FindObjectOfType<GameController>();
    }
    
    private void Update()
    {
        UpdateHUD();
    }
    
    private void UpdateHUD()
    {
        if (gameManager == null) return;
        
        if (coinsText != null)
            coinsText.text = "Coins: " + gameManager.gameData.coins;
        
        if (gemsText != null)
            gemsText.text = "Gems: " + gameManager.gameData.gems;
        
        if (dayText != null)
            dayText.text = "Day " + gameManager.gameData.currentDay + " - " + gameManager.gameData.currentSeason + " - Hour " + gameManager.gameData.currentHour;
        
        if (weatherManager != null)
        {
            if (weatherText != null)
                weatherText.text = "Weather: " + weatherManager.currentWeather.ToString();
            
            if (temperatureText != null)
                temperatureText.text = "Temp: " + weatherManager.temperature.ToString("F1") + "°C";
        }
    }
    
    public void ShowShopUI()
    {
        // To be implemented
        Debug.Log("Show shop UI");
    }
    
    public void ShowInventoryUI()
    {
        // To be implemented
        Debug.Log("Show inventory UI");
    }
    
    public void TogglePause()
    {
        if (gameManager != null)
        {
            // Toggle pause state
        }
    }
}
