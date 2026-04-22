using System;
using System.Linq;
using RimWorld;
using Verse;
using UnityEngine;

namespace Briarkin
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public class HotSwappableAttribute : Attribute
    {
    }
    [HotSwappable]
    public static class Utils
    {
        public static bool debug => true;
        public static void Log(string message)
        {
            if (debug)
            {
                Verse.Log.Message("[Briarkin] " + message);
            }
        }

        public static bool IsTorrentialRain(this Map map)
        {
            return map != null && ModsConfig.OdysseyActive && map.weatherManager.curWeather == DefsOf.TorrentialRain;
        }

        public static bool IsRaining(this Map map)
        {
            return map != null && map.weatherManager.RainRate > 0.1f;
        }
        public static bool TryFormParasiticBond(Pawn parasite, Pawn host)
        {
            if (parasite == null || host == null) return false;

            if (host.HasGene(DefsOf.Bri_PheromoneSecretion) || host.HasGene(DefsOf.Bri_ParasiticBond)) return false;

            RemoveVanillaBond(parasite);
            RemoveVanillaBond(host);
            if (!host.health.hediffSet.HasHediff(DefsOf.Bri_ParasiticBondHediff))
            {
                var hostHediff = (Hediff_ParasiticBondHost)HediffMaker.MakeHediff(DefsOf.Bri_ParasiticBondHediff, host);
                hostHediff.master = parasite;
                host.health.AddHediff(hostHediff);
                var parasiticPower = parasite.health.hediffSet.GetFirstHediffOfDef(DefsOf.Bri_ParasiticPower) as Hediff_ParasiticPower;
                if (parasiticPower == null)
                {
                    parasiticPower = (Hediff_ParasiticPower)HediffMaker.MakeHediff(DefsOf.Bri_ParasiticPower, parasite);
                    parasite.health.AddHediff(parasiticPower);
                }
                parasiticPower.AddBond(host);
                Log($"Successfully formed parasitic bond between {parasite.LabelShort} and {host.LabelShort}.");

                if (!parasite.relations.DirectRelationExists(DefsOf.Bri_ParasiticBondRel, host))
                {
                    parasite.relations.AddDirectRelation(DefsOf.Bri_ParasiticBondRel, host);
                    Log($"Added Bri_ParasiticBondRel relation between {parasite.Name} and {host.Name}");
                }

                if (host.RaceProps.Humanlike)
                {
                    CreateMutualLoveRelationship(parasite, host);
                }

                return true;
            }
            return false;
        }

        private static void CreateMutualLoveRelationship(Pawn pawn1, Pawn pawn2)
        {
            if (LovePartnerRelationUtility.LovePartnerRelationExists(pawn1, pawn2) is false)
            {
                pawn1.relations.AddDirectRelation(PawnRelationDefOf.Lover, pawn2);
                Log($"Created Lover relation from {pawn1.LabelShort} to {pawn2.LabelShort}");
            }
        }

        private static void RemoveVanillaBond(Pawn pawn)
        {
            var bond = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.PsychicBond);
            if (bond != null)
            {
                pawn.health.RemoveHediff(bond);
                var psychicBondHediffWithTarget = bond as HediffWithTarget;
                if (psychicBondHediffWithTarget?.target is Pawn bondedPawn)
                {
                    var bondedPawnPsychicBondHediff = bondedPawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.PsychicBond);
                    if (bondedPawnPsychicBondHediff != null)
                    {
                        bondedPawn.health.RemoveHediff(bondedPawnPsychicBondHediff);
                    }
                }
            }
        }

        public static bool IsWaterBubble(this BodyPartRecord part)
        {
            return part?.def == DefsOf.Bri_TwinidWaterBubble || part?.def == DefsOf.Bri_BeastWaterBubble;
        }

        public static Hediff_ParasiticPower GetParasiticPower(this Pawn pawn)
        {
            return pawn?.health.hediffSet.GetFirstHediffOfDef(DefsOf.Bri_ParasiticPower) as Hediff_ParasiticPower;
        }

        public static Pawn GetParasite(this Pawn pawn)
        {
            var bond = pawn?.health.hediffSet.GetFirstHediffOfDef(DefsOf.Bri_ParasiticBondHediff) as Hediff_ParasiticBondHost;
            return bond?.master;
        }

        public static bool TryGetBondCount(this Pawn pawn, out int bondCount)
        {
            var parasiticPower = pawn.GetParasiticPower();
            bondCount = parasiticPower != null ? parasiticPower.BondCount : 0;
            return parasiticPower != null;
        }

        public static bool CanReceivePheromoneAddictionFrom(this Pawn target, Pawn source)
        {
            Pawn parasite = target.GetParasite();
            if (parasite != null && parasite != source) return false;
            return true;
        }

        public static void HandleRomanceOrLovin(Pawn initiator, Pawn recipient)
        {
            void Apply(Pawn source, Pawn target)
            {
                if (source.HasGene(DefsOf.Bri_ParasiticBond))
                {
                    TryFormParasiticBond(source, target);
                }
                if (source.HasGene(DefsOf.Bri_PheromoneSecretion))
                {
                    if (!target.HasPermanentPheromoneAddiction() && !target.IsPheromoneAddictedTo(source) && target.CanReceivePheromoneAddictionFrom(source))
                    {
                        var addiction = (Hediff_PheromoneAddiction)HediffMaker.MakeHediff(DefsOf.Bri_PheromoneAddiction, target);
                        addiction.master = source;
                        target.health.AddHediff(addiction);
                    }
                }
            }

            Apply(initiator, recipient);
            Apply(recipient, initiator);
        }

        public static bool IsInParasiticBondWith(this Pawn host, Pawn parasite)
        {
            return host.GetParasite() == parasite;
        }

        public static bool HasGene(this Pawn pawn, GeneDef gene)
        {
            return pawn?.genes?.HasActiveGene(gene) ?? false;
        }

        public static T Clone<T>(this T obj)
        {
            if (obj is null) return Activator.CreateInstance<T>();
            return Gen.MemberwiseClone(obj);
        }

        public static Hediff_PheromoneAddiction GetAddictionHediff(this Pawn pawn)
        {
            return pawn?.health.hediffSet.GetFirstHediffOfDef(DefsOf.Bri_PheromoneAddiction) as Hediff_PheromoneAddiction;
        }

        public static bool HasPermanentPheromoneAddiction(this Pawn pawn)
        {
            var hediff = pawn.GetAddictionHediff();
            return hediff != null && hediff.IsPermanent;
        }

        public static bool HasPheromoneWithdrawal(this Pawn pawn)
        {
            var hediff = pawn.GetAddictionHediff();
            return hediff != null && hediff.IsInWithdrawalPhase;
        }

        public static bool IsPheromoneAddictedTo(this Pawn pawn, Pawn master)
        {
            return IsPheromoneAddictedTo(pawn, master, out _);
        }
        public static bool IsPheromoneAddictedTo(this Pawn pawn, Pawn master, out Hediff_PheromoneAddiction hediff)
        {
            hediff = pawn.GetAddictionHediff();
            return hediff != null && hediff.master == master;
        }

        public static float GetRainMultiplier(this Map map, float rainMultiplier, float torrentialRainMultiplier)
        {
            if (!map.IsRaining())
            {
                return 1f;
            }
            return map.IsTorrentialRain() ? torrentialRainMultiplier : rainMultiplier;
        }

        public static bool IsImmuneTo(this Pawn pawn, HediffDef hediff)
        {
            if (pawn.kindDef == DefsOf.Bri_BriarBeast && (hediff == DefsOf.Bri_ExcessiveBleeding || hediff == DefsOf.Bri_EntwineHediff))
            {
                return true;
            }
            if (hediff == DefsOf.Bri_ExcessiveBleeding)
            {
                if (pawn.kindDef == DefsOf.Bri_Twinid || pawn.kindDef == DefsOf.Bri_BriarBeast || pawn.RaceProps.IsFlesh is false)
                {
                    return true;
                }
            }
            return false;
        }

        public static void DoWaterExplosion(Pawn source)
        {
            if (!source.Spawned) return;

            Map map = source.Map;
            IntVec3 position = source.Position;

            GenExplosion.DoExplosion(
                center: position,
                map: map,
                radius: 5f,
                damType: DefsOf.Bri_WaterExplosion,
                instigator: source,
                postExplosionSpawnThingDef: ThingDefOf.Filth_Water,
                postExplosionSpawnChance: 1f
            );

            foreach (Thing thing in GenRadial.RadialDistinctThingsAround(position, map, 5f, true))
            {
                if (thing is Pawn p)
                {
                    p.health.AddHediff(DefsOf.Bri_Drenched);
                }
            }
        }

        public static Pawn lastExplodedPawn = null;
        public static void DoShatterspleenExplosion(this Pawn pawn)
        {
            if (!pawn.Spawned || lastExplodedPawn == pawn) return;
            lastExplodedPawn = pawn;
            float radius = 10f;
            if (pawn.Map.IsRaining()) radius *= 2f;

            var victims = GenRadial.RadialDistinctThingsAround(pawn.Position, pawn.Map, radius, true).OfType<Pawn>()
                                   .Where(p => p != pawn && GenSight.LineOfSight(pawn.Position, p.Position, pawn.Map))
                                   .ToList();
            Log($"Shatterspleen triggered by {pawn.LabelShort} at {pawn.Position}. Radius: {radius}. Victims: {victims.Count}.");

            foreach (Pawn p in victims)
            {
                if (p.kindDef == DefsOf.Bri_BriarBeast) continue;

                p.health.AddHediff(DefsOf.Bri_ExcessiveBleeding);
                for (int i = 0; i < 3; i++)
                {
                    DamageInfo dinfo = new DamageInfo(DefsOf.Bri_ScratchBleed, 2, 1.0f, -1, pawn);
                    p.TakeDamage(dinfo);
                }
            }

            Messages.Message("Bri_ShatterspleenDeath".Translate(pawn.LabelShort), new TargetInfo(pawn.Position, pawn.Map), MessageTypeDefOf.NegativeEvent);
        }

        public static void MakeDessicatedCorpse(this Pawn pawn)
        {
            if (pawn.Corpse != null)
            {
                pawn.Corpse.Strip();
                var compRottable = pawn.Corpse.GetComp<CompRottable>();
                compRottable.RotProgress = compRottable.PropsRot.TicksToDessicated;
            }
        }

        public static void HandleLovinOutcome(Pawn pawnA, Pawn pawnB)
        {
            HandleRomanceOrLovin(pawnA, pawnB);
            if (pawnA.HasGene(DefsOf.Bri_ParasiticBond))
            {
                TryGainPsyfocus(pawnA);
            }
            if (pawnB.HasGene(DefsOf.Bri_ParasiticBond))
            {
                TryGainPsyfocus(pawnB);
            }
            pawnA.GetAddictionHediff()?.NotifyInteraction(lovin: true);
            pawnB.GetAddictionHediff()?.NotifyInteraction(lovin: true);
        }

        private static void TryGainPsyfocus(Pawn pawn)
        {
            if (ModsConfig.RoyaltyActive && pawn.HasPsylink)
            {
                pawn.psychicEntropy?.OffsetPsyfocusDirectly(0.1f);
            }
        }

        public static void TryIncreasePheromoneAddictionFromPsycast(Pawn caster, Pawn target, AbilityDef abilityDef)
        {
            if (!ModsConfig.RoyaltyActive) return;
            if (caster == null || target == null || caster == target) return;
            if (!target.IsPheromoneAddictedTo(caster, out var addiction)) return;

            float severityIncrease = 0f;

            if (abilityDef == DefsOf.WordOfJoy || abilityDef == DefsOf.WordOfTrust || abilityDef == DefsOf.WordOfInspiration)
            {
                severityIncrease = 0.05f;
            }
            else if (abilityDef == DefsOf.WordOfLove)
            {
                severityIncrease = 0.1f;
            }
            else if (abilityDef == DefsOf.Beckon)
            {
                severityIncrease = 0.05f;
            }

            if (severityIncrease > 0f)
            {
                addiction.Severity = Mathf.Min(1f, addiction.Severity + severityIncrease);
            }
        }
    }
}
