using HarmonyLib;
using RimWorld;
using Verse;
using System.Linq;

namespace Briarkin
{
    [HarmonyPatch(typeof(FireUtility), "TryAttachFire")]
    public static class FireUtility_TryAttachFire_Patch
    {
        public static void Postfix(Thing t)
        {
            if (t is Pawn pawn && pawn.kindDef == DefsOf.Bri_BriarBeast)
            {
                BodyPartRecord bubble = pawn.RaceProps.body.AllParts.FirstOrDefault(x => x.IsWaterBubble());
                if (!pawn.health.hediffSet.PartIsMissing(bubble))
                {
                    pawn.TakeDamage(new DamageInfo(DamageDefOf.Cut, 999f, 99f, -1f, null, bubble));
                }
            }
        }
    }
}
