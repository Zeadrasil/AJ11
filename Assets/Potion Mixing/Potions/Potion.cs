using UnityEngine;

public readonly struct Potion
{
    public readonly int recipeID;

    public readonly float[] elements;

    public Potion(int recipeID, float[] elements)
    {
        this.recipeID = recipeID;
        this.elements = elements;
    }
}
