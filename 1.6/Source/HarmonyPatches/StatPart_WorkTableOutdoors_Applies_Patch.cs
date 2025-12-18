using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(StatPart_WorkTableOutdoors), "Applies", new Type[] { typeof(ThingDef), typeof(Map), typeof(IntVec3) })]
    public static class StatPart_WorkTableOutdoors_Applies_Patch
    {
        public static void Postfix(ref bool __result, ThingDef def)
        {
            if (def == DefsOf.Bri_WeaversTable)
            {
                __result = false;
            }
        }
    }
}
