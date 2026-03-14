using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    public Transform CamTransform;
    public GameObject DirectionLight;
    public Transform LightTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //CamTransform = this.GetComponent<Transform>();
        //DirectionLight = GameObject.Find("Directional Light");
        //LightTransform = DirectionLight.GetComponent<Transform>();
        //Debug.Log(CamTransform.localPosition);
        //Debug.Log(LightTransform.localPosition);
    }

    int GenerateCharacter(string name, int level)
    {
        Debug.LogFormat("Character: {0} - Level: {1}", name, level);
        return level += 5;
    }

    public bool CanAfford(int price, int currentGold)
    {
        if (price <= currentGold)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// Test comment
    /// </summary>
    public void testmethod(int i)
    {
        Debug.Log(i);
    }
}
