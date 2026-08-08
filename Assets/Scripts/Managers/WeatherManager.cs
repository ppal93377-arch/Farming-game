using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance { get; private set; }
    
    public enum WeatherType { Sunny, Cloudy, Rain, Storm, Fog, Heatwave, Snow }
    public WeatherType currentWeather = WeatherType.Sunny;
    public float temperature = 20f;
    public float humidity = 50f;
    public float windSpeed = 0f;
    
    private float weatherChangeTimer = 0f;
    private float weatherChangeInterval = 300f; // 5 minutes
    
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
        weatherChangeTimer += Time.deltaTime;
        
        if (weatherChangeTimer >= weatherChangeInterval)
        {
            ChangeWeather();
            weatherChangeTimer = 0f;
        }
    }
    
    private void ChangeWeather()
    {
        int weatherChance = Random.Range(0, 7);
        currentWeather = (WeatherType)weatherChance;
        
        UpdateWeatherConditions();
    }
    
    private void UpdateWeatherConditions()
    {
        switch (currentWeather)
        {
            case WeatherType.Sunny:
                temperature = 25f;
                humidity = 40f;
                windSpeed = 5f;
                break;
            case WeatherType.Cloudy:
                temperature = 20f;
                humidity = 60f;
                windSpeed = 10f;
                break;
            case WeatherType.Rain:
                temperature = 15f;
                humidity = 90f;
                windSpeed = 15f;
                break;
            case WeatherType.Storm:
                temperature = 12f;
                humidity = 95f;
                windSpeed = 30f;
                break;
            case WeatherType.Fog:
                temperature = 10f;
                humidity = 100f;
                windSpeed = 0f;
                break;
            case WeatherType.Heatwave:
                temperature = 35f;
                humidity = 20f;
                windSpeed = 5f;
                break;
            case WeatherType.Snow:
                temperature = -5f;
                humidity = 70f;
                windSpeed = 20f;
                break;
        }
    }
    
    public float GetWeatherEffect(string cropName)
    {
        // Return growth multiplier based on weather
        switch (currentWeather)
        {
            case WeatherType.Sunny: return 1.2f;
            case WeatherType.Cloudy: return 1.0f;
            case WeatherType.Rain: return 0.8f;
            case WeatherType.Storm: return 0.5f;
            case WeatherType.Fog: return 0.7f;
            case WeatherType.Heatwave: return 0.6f;
            case WeatherType.Snow: return 0.3f;
            default: return 1.0f;
        }
    }
}
