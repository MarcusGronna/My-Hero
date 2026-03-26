using UnityEngine;

public class ItemBehavior : MonoBehaviour
{
    public GameManager GameManager;
    void Start()
    {
        GameManager = GameObject.Find("Game Manager")
            .GetComponent<GameManager>();    
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            Destroy(transform.gameObject);

            GameManager.HP++;
            GameManager.Items += 1;

            Debug.Log("Item collected!");

            GameManager.PrintLootReport();

            foreach (Loot loot in GameManager.LootStack)
            {
                Debug.Log(loot.Name);
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
