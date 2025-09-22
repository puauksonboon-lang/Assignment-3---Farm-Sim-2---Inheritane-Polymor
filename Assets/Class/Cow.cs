using UnityEngine;
using System.Collections.Generic;

public class Cow : Animal
{
    private float milk;
    public float Milk
    {
        get => milk;
        set => milk = (value < 0) ? 0 : value;
    }

    // Override Init
    public override void Init(string newName, int newHunger, int newHappiness)
    {
        base.Init(newName, newHunger, newHappiness);
        Milk = 0;
    }

    // Override MakeSound
    public override void MakeSound()
    {
        Debug.Log($"{Name} says Moo!");
    }

    // Method 
    public void Moo()
    {
        AdjustHappiness(+10);
        Debug.Log($"{Name} feels happier! Happiness: {Happiness}");
        GetStatus();
    }
}