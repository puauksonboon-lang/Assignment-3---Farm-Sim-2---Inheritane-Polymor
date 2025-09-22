using UnityEngine;
using System.Collections.Generic;

public class Animal : MonoBehaviour
{
    // Properties
    private string name;
    public string Name
    {
        get => name;
        set => name = (value == "") ? "Animal" : value;   
    }

    private int hunger;
    public int Hunger
    {
        get => hunger;
        set => hunger = (value < 0) ? 0 : value;         
    }

    private int happiness;
    public int Happiness
    {
        get => happiness;
        set => happiness = (value < 0) ? 0 : value;       
    }

    // Init (ตั้งค่าเริ่มต้น)
    public virtual void Init(string newName, int newHunger, int newHappiness)
    {
        Name = newName;
        Hunger = newHunger;
        Happiness = newHappiness;
    }
    // Adjust Methods
    public void AdjustHunger(int adjust)
    {
        Hunger += adjust;
        if (Hunger < 0) Hunger = 0;
    }

    public void AdjustHappiness(int adjust)
    {
        Happiness += adjust;
        if (Happiness < 0) Happiness = 0;
    }

    // Method Overloading (Feed)
    public void Feed(int amount)
    {
        AdjustHunger(-amount);  
        Debug.Log($"{Name} was fed {amount} units of food. Hunger: {Hunger}, Happiness: {Happiness}");
    }

    public void Feed(string foodName, int amount)
    {
        AdjustHunger(-amount);   
        Debug.Log($"{Name} was fed {amount} units of {foodName}. Hunger: {Hunger}, Happiness: {Happiness}");
    }

    // GetStatus
    public void GetStatus()
    {
        Debug.Log($"Animal Name: {Name} | Hunger: {Hunger} | Happiness: {Happiness}");
    }

    // Method Overriding (MakeSound)

    public virtual void MakeSound()
    {
        Debug.Log($"{Name} makes a sound.");
    }
}

    

