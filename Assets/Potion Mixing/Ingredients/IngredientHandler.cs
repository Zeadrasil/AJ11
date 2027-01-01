using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class IngredientHandler : Singleton<IngredientHandler>
{
    private readonly List<List<string>> ingredientsByTier = new();
    private readonly Dictionary<string, IngredientType> ingredients = new();

    protected override void AwakeContinued()
    {

        //TODO: Add JSON modding support for adding/removing ingredients
        //IMPORTANT: If element modding support eventually gets added, add something to do support for that
        //Load up default ingredient types


    }

    public float GetIngredientVarianceRating(string name)
    {
        //Verify parameters
        if (ingredients.TryGetValue(name, out IngredientType type))
        {
            float basePower = 0;
            float variance = 0;
            for (int i = 0; i < type.baseElements.Length; i++)
            {
                basePower += type.baseElements[i];
                variance -= type.minElementVariation[i];
                variance += type.maxElementVariation[i];
            }
            return System.MathF.Round(variance / (basePower + variance), 0);

        }
        else
        {
            throw new System.ArgumentException($"Ingredient {name} not found. Check for typo?", "name");
        }
    }

    public float GetIngredientPurityRating(string name)
    {
        //Verify parameters
        if (ingredients.TryGetValue(name, out IngredientType type))
        {
            float basePower = 0;
            float impurity = 0;
            for (int i = 0; i < type.baseElements.Length; i++)
            {
                if (type.consideredImpurities[i])
                {
                    impurity += type.maxElementVariation[i];
                    impurity += type.baseElements[i];
                }
                else
                {
                    basePower += type.baseElements[i];
                }
            }
            return System.MathF.Round(basePower / (basePower + impurity), 0);

        }
        else
        {
            throw new System.ArgumentException($"Ingredient {name} not found. Check for typo?", "name");
        }
    }

    public string GetRandomIngredient(int tier)
    {
        //Verify parameters
        if(tier > ingredientsByTier.Count - 1 || tier < 0)
        {
            throw new System.ArgumentOutOfRangeException("tier", $"Tier must be an integer between 0 and {ingredientsByTier.Count - 1} (inclusive)");
        }
        else
        {
            List<string> options = ingredientsByTier[tier];
            int result = Random.Range(0, options.Count);
            return options[result];
        }
    }

    public int GetTierCount()
    {
        return ingredientsByTier.Count;
    }

    public int GetIngredientCountInTier(int tier)
    {
        //Verify parameters
        if (tier > ingredients.Count - 1 || tier < 0)
        {
            throw new System.ArgumentOutOfRangeException("tier", $"Tier must be an integer between 0 and {ingredients.Count - 1} (inclusive)");
        }
        else
        {
            return ingredientsByTier[tier].Count;
        }
    }

    public int GetIngredientCount()
    {
        return ingredients.Count;
    }

    public int GetCountInTier(int tier)
    {
        //Verfiy Parameters
        if (tier > ingredientsByTier.Count - 1 || tier < 0)
        {
            throw new System.ArgumentOutOfRangeException("tier", $"Tier must be an integer between 0 and {ingredientsByTier.Count - 1} (inclusive)");
        }
        else
        {
            return ingredientsByTier[tier].Count;
        }
    }

    public Ingredient GenerateIngredient(string name)
    {
        //Verify Parameters
        if(ingredients.TryGetValue(name, out IngredientType type))
        {
            //Generate elemental variations for this specific item
            float[] elements = new float[type.baseElements.Length];
            //Use a for loop to generate elements so that element count can be easily changed later if necessary
            for(int i = 0;  i < type.baseElements.Length; i++)
            {
                //Base + variation, all getting rounded
                //Round at element instead of only at display because that prevents two things with same display from behaving differetly
                elements[i] = System.MathF.Round(type.baseElements[i] + Random.Range(type.minElementVariation[i], type.maxElementVariation[i]), 2);
            }
            return new Ingredient(name, elements);
        }
        else
        {
            throw new System.ArgumentException($"Ingredient {name} not found. Check for typo?", "name");
        }
    }
}
