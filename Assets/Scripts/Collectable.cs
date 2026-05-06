using UnityEngine;

public class Collectable
{
    public string name;    
}

public class Potion : Collectable
{
    public Potion()
    {
        name = "Potion";
    }
}

public class Antidote : Collectable
{
    public Antidote()
    {
        name = "Antidote";
    }
}