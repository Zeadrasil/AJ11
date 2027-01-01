using System;
using UnityEngine;

[Serializable]
public readonly struct IngredientType
{
    public readonly string name;
    public readonly string description;
    public readonly int tier;

    public readonly bool[] consideredImpurities;

    public readonly float[] baseElements;

    public readonly float[] minElementVariation;

    public readonly float[] maxElementVariation;
    //TODO: Attach icons for ingredients

    public IngredientType(string name, string description, int tier, bool[] consideredImpurities, float[] baseElements, float[] minElementVariation, float[] maxElementVariation)
    {
        this.name = name;
        this.description = description;
        this.tier = tier;
        this.consideredImpurities = consideredImpurities;
        this.baseElements = baseElements;
        this.minElementVariation = minElementVariation;
        this.maxElementVariation = maxElementVariation;
    }
}
