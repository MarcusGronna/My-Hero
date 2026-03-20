using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour, IManager
{
    public Button WinButton;
    public Button LossButton;

    public int MaxItems = 4;
    public TMP_Text HealthText;
    public TMP_Text ItemText;
    public TMP_Text ProgressText;

    private string _state;

    public string State { 
        get { return _state; }
        set { _state = value; }
    }

    void Start()
    {
        ItemText.text += _itemsCollected;
        HealthText.text += _playerHP;
        Initialize();
    }

    public void Initialize()
    {
        _state = "Game manager initialized...";
        Debug.Log(State);
    }

    private int _itemsCollected = 0;
    private int _playerHP = 1;

    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            _itemsCollected = value;
            ItemText.text = "Items: " + Items;

            if (_itemsCollected >= MaxItems)
            {
                UpdateScene("You've found all the items!");

                WinButton.gameObject.SetActive(true);
            }
            else
            {
                ProgressText.text = "Item found, only" + (MaxItems - _itemsCollected) + "more to go!";
            }

            Debug.LogFormat("Items: {0}", _itemsCollected);
        }
    }

    public void RestartScene()
    {
        Utilities.RestartLevel(0);
    }

    private void UpdateScene(string progressText)
    {
        ProgressText.text = progressText;
        Time.timeScale = 0f;
    }

    public int HP
    {
        get
        {
            return _playerHP;
        }
        set
        {
            _playerHP = value;
            HealthText.text = "Health: " + HP;
            Debug.LogFormat("Lives: {0}", _playerHP);

            if (_playerHP <= 0)
            {
                UpdateScene("You lost all your lives!");

                LossButton.gameObject.SetActive(true);
            }
            else
            {
                ProgressText.text = "Ouch... that's got to hurt!";
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}

