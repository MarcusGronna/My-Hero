public struct Loot
{
    public string Name { get; set; }
    public int Rarity { get; set; }

    public Loot(string name, int rarity)
    {
        Name = name;
        Rarity = rarity;
    }
}
