using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace Briarkin
{
    [HarmonyPatch(typeof(Building_Door), "PawnCanOpen")]
    public static class Building_Door_PawnCanOpen_Patch
    {
        public static void Postfix(Pawn p, ref bool __result)
        {
            if (!__result && p.GetLord()?.LordJob is LordJob_Assassins)
            {
                __result = true;
            }
        }
    }
}
