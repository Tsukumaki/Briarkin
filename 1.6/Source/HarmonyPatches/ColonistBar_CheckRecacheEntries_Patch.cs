using HarmonyLib;
using RimWorld;

namespace Briarkin
{
    [HarmonyPatch(typeof(ColonistBar), nameof(ColonistBar.CheckRecacheEntries))]
    public class ColonistBar_CheckRecacheEntries_Patch
    {
        public static void Postfix(ColonistBar __instance)
        {
            var cachedEntries = __instance.cachedEntries;
            for (int i = cachedEntries.Count - 1; i >= 0; i--)
            {
                var entry = cachedEntries[i];
                if (entry.pawn != null)
                {
                    var hediff = entry.pawn.GetAddictionHediff();
                    if (hediff != null && hediff.IsThrall)
                    {
                        cachedEntries.RemoveAt(i);
                    }
                }
            }
        }
    }
}
