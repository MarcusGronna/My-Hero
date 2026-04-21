using System;
using UnityEngine;

[Serializable]
public struct Weapon
{
    public string Name;
    public int Damage;

    public Weapon(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }

    public void PrintWeaponStats()
    {
        Debug.Log($"Weapon: {Name} - {Damage} DMG");
    }
}
