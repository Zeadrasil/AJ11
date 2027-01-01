using UnityEngine;

public readonly struct Ingredient
{
    public readonly string name;
    public readonly float[] elements;

    public Ingredient(string name, float[] elements)
    {
        this.name = name;
        this.elements = elements;
    }
}
