using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class WebRequestManager : MonoBehaviour, IManager
{
    private string _url = "https://api.open-meteo.com/v1/forecast?latitude=40.71&longitude=-74.01&current_weather=true";
    private string _state;
    public string State { get => _state; set => _state = value; }
    public Light DirectionalLight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void Initialize()
    {
        _state = "Web request manager initialized...";
        Debug.Log(_state);

        StartCoroutine(FetchData());
    }

    private IEnumerator FetchData()
    {
        var request = UnityWebRequest.Get(_url);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonResponse = request.downloadHandler.text;
            WeatherData weather = JsonUtility.FromJson<WeatherData>(jsonResponse);

            Debug.Log(weather.current_weather.temperature);
            Debug.Log(weather.current_weather.is_day);

            UpdateLighting(weather);
        }
        else
        {
            Debug.Log(request.error);
        }

        Debug.LogFormat("WebRequest.Result: {1} - {0}  ", request.result, request.method);
    }

    private void UpdateLighting(WeatherData weather)
    {
        if (weather.current_weather.is_day == 1)
        {
            DirectionalLight.intensity = weather.current_weather.temperature / 4;
        }
        else
        {
            DirectionalLight.intensity = 0.0f;
        }
    }
}
