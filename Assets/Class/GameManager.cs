using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public Cow cow1;
    public Chicken chicken1;
    public Sheep sheep1;   
    public List<Animal> animals = new List<Animal>();

    void Start()
    {
        
        cow1.Init("Miltank", 30, 0);
        animals.Add(cow1);

        chicken1.Init("Torchic", 15, 0);
        animals.Add(chicken1);

        sheep1.Init("Mareep", 25, 0);
        animals.Add(sheep1);

        
        Debug.Log($"{animals.Count} animals in total on the farm");

        
        foreach (Animal a in animals)
        {
            a.GetStatus();
            a.Feed(2);
            a.MakeSound();
        }

       
        cow1.Feed("Sitrus Berry", 1);
        chicken1.Feed("Pomeg Berry", 1);
        sheep1.Feed("Grepa Berry", 1);

       
        cow1.Moo();
        chicken1.Sleep();
        sheep1.Shear();
    }
}

