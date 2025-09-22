using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sheep : Animal
{
    private int wool;
    public int Wool
    {
        get => wool;
        set => wool = (value < 0) ? 0 : value;
    }

    // Override Init
    public override void Init(string newName, int newHunger, int newHappiness)
    {
        base.Init(newName, newHunger, newHappiness);
        Wool = 0;
    }

    // Override MakeSound
    public override void MakeSound()
    {
        Debug.Log($"{Name} says Baa!");
    }

    // Method  Sheep
    public void Shear()
    {
        if (Wool > 0)
        {
            Debug.Log($"{Name} was sheared! Wool collected: {Wool}");
            Wool = 0;
        }
        else
        {
            Debug.Log($"{Name} has no wool to shear.");
        }
    }
}