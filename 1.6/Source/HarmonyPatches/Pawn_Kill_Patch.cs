using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;
using System.Linq;

namespace Briarkin
{
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.Kill))]
    public static class Pawn_Kill_Patch
    {
        private static HashSet<Pawn> explodedPawnsThisTick = new HashSet<Pawn>();

        public static bool Prefix(Pawn __instance, DamageInfo? dinfo, Hediff exactCulprit, ref bool __state)
        {
            if (__instance.kindDef == DefsOf.Bri_BriarBeast)
            {
                var corePart = __instance.RaceProps.body.corePart;
                if (PawnCapacityUtility.CalculatePartEfficiency(__instance.health.hediffSet, corePart) > 0)
                {
                    __state = false;
                    return false;
                }
            }

            if (explodedPawnsThisTick.Contains(__instance))
            {
                __state = false;
                return true;
            }

            bool shouldExplode = __instance.health.hediffSet.HasHediff(DefsOf.Bri_ExcessiveBleeding);

            if (dinfo.HasValue && dinfo.Value.Def == DefsOf.Bri_ScratchBleed)
            {
                shouldExplode = true;
            }

            if (exactCulprit != null && exactCulprit.def == DefsOf.Bri_ExcessiveBleeding)
            {
                shouldExplode = true;
            }

            if (shouldExplode)
            {
                explodedPawnsThisTick.Add(__instance);
                __state = true;
                __instance.DoShatterspleenExplosion();
            }
            else
            {
                __state = false;
            }
            return true;
        }

        public static void Postfix(Pawn __instance, bool __state)
        {
            if (__instance.Dead is false) return;
            if (__state)
            {
                __instance.MakeDessicatedCorpse();
            }

            if (__instance.HasGene(DefsOf.Bri_ParasiticBond))
            {
                foreach (var relation in __instance.relations.DirectRelations.Where(r => r.def == DefsOf.Bri_ParasiticBondRel))
                {
                    if (relation.otherPawn != null && !relation.otherPawn.Dead && relation.otherPawn.Spawned)
                    {
                        relation.otherPawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Berserk);
                    }
                }
            }
            Pawn master = __instance.GetParasite();
            if (master != null)
            {
                Utils.Log($"Pawn {__instance.LabelShort} who died had a parasitic master: {master.LabelShort}. Decrementing bond count.");
                var parasiticPower = master.GetParasiticPower();
                if (parasiticPower != null)
                {
                    parasiticPower.RemoveBond(__instance);
                }
            }
            explodedPawnsThisTick.Remove(__instance);
        }
    }
}
