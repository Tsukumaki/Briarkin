using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(VerbProperties), "AdjustedRange")]
    public static class VerbProperties_AdjustedRange_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(Verb ownerVerb, Thing attacker, ref float __result)
        {
            if (ownerVerb is Verb_CastAbility castAbility && castAbility.ability?.def == DefsOf.Bri_Entwine)
            {
                Map map = attacker.MapHeld;
                if (map.IsRaining())
                {
                    __result *= 2f;
                }
            }
        }
    }
}
