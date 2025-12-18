using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Briarkin
{
    [StaticConstructorOnStartup]
    public static class RecipeInjector
    {
        static RecipeInjector()
        {
            DefsOf.Bri_WeaversTable.recipes ??= new List<RecipeDef>();
            var workbenches = new[] { DefsOf.DrugLab, DefsOf.ElectricTailoringBench, DefsOf.ElectricSmithy, DefsOf.TableMachining };
            foreach (var recipe in workbenches.SelectMany(x => x.AllRecipes))
            {
                if (!DefsOf.Bri_WeaversTable.AllRecipes.Contains(recipe))
                {
                    DefsOf.Bri_WeaversTable.AllRecipes.Add(recipe);
                }
            }
            foreach (RecipeDef recipe in DefDatabase<RecipeDef>.AllDefs)
            {
                if (recipe.recipeUsers != null)
                {
                    foreach (ThingDef recipeUser in recipe.recipeUsers)
                    {
                        if (workbenches.Contains(recipeUser))
                        {
                            if (!DefsOf.Bri_WeaversTable.AllRecipes.Contains(recipe))
                            {
                                DefsOf.Bri_WeaversTable.AllRecipes.Add(recipe);
                            }
                        }
                    }
                }
            }
        }
    }
}
