using Cookbook.Recipes.Ingredients;

namespace Cookbook.Recipes
{
     public class Recipe
     {
          public IEnumerable<Ingredient> Ingredients { get; }

          public Recipe(IEnumerable<Ingredient> ingredients)
          {

          }
     }
}