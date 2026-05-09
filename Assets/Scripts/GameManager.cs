using CustomExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour, IManager
{
    public Button WinButton;
    public Button LossButton;

    public delegate void DebugDelegate(string newTetx);
    public DebugDelegate debug = Print;

    public int MaxItems = 4;
    public TMP_Text HealthText;
    public TMP_Text ItemText;
    public TMP_Text ProgressText;

    public Stack<Loot> LootStack = new Stack<Loot>();

    private string _state;

    public string State
    {
        get { return _state; }
        set { _state = value; }
    }

    void OnEnable()
    {
        PlayerBehaviour.playerJump += HandlePlayerJump;
        debug("Jump event subscribed...");
    }

    void OnDisable()
    {
        PlayerBehaviour.playerJump -= HandlePlayerJump;
        debug("Jump event unsubscribed...");
    }

    public void HandlePlayerJump()
    {
        debug("Player has jumped...");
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

        _state.FancyDebug();
        //Debug.Log(State);

        debug(_state);
        LogWithDelegate(debug);



        LootStack.Push(new Loot("Sword of Doom", 5));
        LootStack.Push(new Loot("HP Boost", 1));
        LootStack.Push(new Loot("Golden Key", 3));
        LootStack.Push(new Loot("Pair of Winged Boots", 2));
        LootStack.Push(new Loot("Mythril Bracers", 4));

        var itemShop = new Shop<Collectable>();

        //Debug.Log("Items for sale: " + itemShop.inventory.Count);

        itemShop.AddItem(new Potion());
        itemShop.AddItem(new Antidote());
        itemShop.AddItem(new Antidote());
        itemShop.AddItem(new Antidote());
        //Debug.Log("Items for sale: " + itemShop.inventory.Count + "\n Item is: " + itemShop.inventory[0]);
        //Debug.Log("How many Potions? " + itemShop.GetStockCount<Potion>());
        //Debug.Log("How many Antidotes? " + itemShop.GetStockCount<Antidote>());

    }

    private int _itemsCollected = 0;
    private int _playerHP = 1;

    public static void Print(string newText)
    {
        Debug.Log(newText);
    }

    public void LogWithDelegate(DebugDelegate del)
    {
        del("Delegating the debug task...");
    }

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
        try
        {
            Utilities.RestartLevel(-10);
            debug("Level successfully restarted...");
        }
        catch (ArgumentException ex)
        {
            Utilities.RestartLevel(0);
            debug("Reverting to scene 0: " + ex.ToString());
        }
        finally
        {
            debug("Level restart has completed...");
        }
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

    public void PrintLootReport()
    {
        var currentItem = LootStack.Pop();
        var nextItem = LootStack.Peek();
        Debug.LogFormat("You got a {0}! You've got a good chance of finding a {1} next!", currentItem, nextItem);
        Debug.LogFormat("There are {0} random loot items waiting for you!", LootStack.Count);
        FilterLoot();
    }

    public void FilterLoot()
    {
        var loot = LootStack.Where(item => LootPredicate(item)).ToList();

        foreach (var item in loot)
        {
            Debug.Log($"The filtered loot item is {item.Name}");
        }
    }

    public bool LootPredicate(Loot item)
    {
        return item.Rarity >= 3;
    }
}

