using UnityEngine;
using System.Collections.Generic;

public class Chicken : Animal
{
    
    // Property  Chicken
    private int eggs;
    public int Eggs
    {
        get => eggs;
        set => eggs = (value < 0) ? 0 : value;
    }

    // Override Init
    public override void Init(string newName, int newHunger, int newHappiness)
    {
        base.Init(newName, newHunger, newHappiness);
        Eggs = 0;
    }

    // Override MakeSound
    public override void MakeSound()
    {
        Debug.Log($"{Name} says Cluck!");
    }

    // Method Chicken
    public void Sleep()
    {
        AdjustHappiness(+10);
        Debug.Log($"{Name} is sleeping... Hunger: {Hunger}, Happiness: {Happiness}");
    }
}