using System;
using UnityEngine;

[Serializable]
public class WeatherJSON
{
    public CurrentWeather current_weather;
}

[Serializable]
public class CurrentWeather
{
    public float temperature;
    public int is_day;
}