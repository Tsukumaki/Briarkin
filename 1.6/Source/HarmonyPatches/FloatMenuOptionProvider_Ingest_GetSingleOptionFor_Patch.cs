using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(FloatMenuOptionProvider_Ingest), nameof(FloatMenuOptionProvider_Ingest.GetSingleOptionFor))]
    public static class FloatMenuOptionProvider_Ingest_GetSingleOptionFor_Patch
    {
        static void Postfix(Thing clickedThing, FloatMenuContext context, ref FloatMenuOption __result)
        {
            if (__result != null && clickedThing.def == DefsOf.Bri_SeedOfYouth && context.FirstSelectedPawn.ageTracker.AgeBiologicalYears < 20f)
            {
                string text = clickedThing.def.ingestible.ingestCommandString.Formatted(clickedThing.LabelShort);
                __result = new FloatMenuOption(text + ": " + "Bri_AgeNotSuitable".Translate().CapitalizeFirst(), null);
            }
        }
    }
}
