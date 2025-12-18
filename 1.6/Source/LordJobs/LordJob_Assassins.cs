using RimWorld;
using Verse;
using System.Collections.Generic;
using System.Linq;
using Verse.AI;
using Verse.AI.Group;

namespace Briarkin
{
    public class LordJob_Assassins : LordJob_AssaultThings
    {
        private bool letterSent = false;
        private const float ProximityRadius = 15f;

        public LordJob_Assassins() { }
        public LordJob_Assassins(Faction faction, List<Thing> targets) : base(faction, targets) { }

        public override void LordJobTick()
        {
            base.LordJobTick();
            
            if (!letterSent && Find.TickManager.TicksGame % 60 == 0 && lord.ownedPawns.Count > 0)
            {
                Pawn assassin = lord.ownedPawns[0];
                if (assassin.Spawned)
                {
                    List<Pawn> playerPawns = assassin.Map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer);
                    
                    for (int i = 0; i < playerPawns.Count; i++)
                    {
                        if (assassin.Position.DistanceTo(playerPawns[i].Position) <= ProximityRadius)
                        {
                            Find.LetterStack.ReceiveLetter("Bri_AssassinsApproachLabel".Translate(),
                                "Bri_AssassinsApproachText".Translate(),
                                LetterDefOf.ThreatBig,
                                assassin);
                            letterSent = true;
                            break;
                        }
                    }
                }
            }
        }

        public override StateGraph CreateGraph()
        {
            StateGraph graph = base.CreateGraph();

            LordToil assaultToil = graph.lordToils.FirstOrDefault(t => t is LordToil_AssaultThings);
            LordToil exitToil = new LordToil_ExitMap(LocomotionUrgency.Jog, canDig: true, interruptCurrentJob: true);
            graph.AddToil(exitToil);

            Transition fleeTransition = new Transition(assaultToil, exitToil);
            fleeTransition.AddTrigger(new Trigger_Custom((TriggerSignal sig) =>
            {
                return things.All(t => t.Destroyed || (t is Pawn p && p.Dead));
            }));
            
            LordToil travelToil = graph.lordToils.FirstOrDefault(t => t is LordToil_Travel);
            if (travelToil != null)
            {
                Transition fleeTransitionTravel = new Transition(travelToil, exitToil);
                fleeTransitionTravel.AddTrigger(new Trigger_Custom((TriggerSignal sig) =>
                {
                    return things.All(t => t.Destroyed || (t is Pawn p && p.Dead));
                }));
                graph.AddTransition(fleeTransitionTravel);
            }

            graph.AddTransition(fleeTransition);

            return graph;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref letterSent, "letterSent", false);
        }
    }
}
