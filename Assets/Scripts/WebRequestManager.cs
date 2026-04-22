using UnityEngine;

public class WebRequestManager : MonoBehaviour, IManager
{
    private string _state;
    public string State { get => _state; set => _state = value; }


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
    }
}
