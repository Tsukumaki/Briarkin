using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace Briarkin
{
    public class LordJob_SacredTreeWorship : LordJob
    {
        private Thing sacredTree;


        public LordJob_SacredTreeWorship()
        {
        }

        public LordJob_SacredTreeWorship(Thing sacredTree)
        {
            this.sacredTree = sacredTree;
        }

        public override StateGraph CreateGraph()
        {
            StateGraph stateGraph = new StateGraph();
            
            LordToil_Travel lordToil_Travel = new LordToil_Travel(sacredTree.InteractionCell);
            stateGraph.AddToil(lordToil_Travel);
            
            LordToil_SacredTreeWorship lordToil_SacredTreeWorship = new LordToil_SacredTreeWorship(sacredTree);
            stateGraph.AddToil(lordToil_SacredTreeWorship);
            
            LordToil_ExitMap lordToil_ExitMap = new LordToil_ExitMap();
            stateGraph.AddToil(lordToil_ExitMap);
            
            LordToil_AssaultColony lordToil_Assault = new LordToil_AssaultColony();
            stateGraph.AddToil(lordToil_Assault);

            stateGraph.StartingToil = lordToil_Travel;

            Transition transition = new Transition(lordToil_Travel, lordToil_SacredTreeWorship);
            transition.AddTrigger(new Trigger_Memo("TravelArrived"));
            stateGraph.AddTransition(transition);

            Transition transitionLeave = new Transition(lordToil_SacredTreeWorship, lordToil_ExitMap);
            transitionLeave.AddTrigger(new Trigger_Memo("SacredTreeLost"));
            transitionLeave.AddPostAction(new TransitionAction_EndAllJobs());
            stateGraph.AddTransition(transitionLeave);

            Transition transitionHostile = new Transition(lordToil_SacredTreeWorship, lordToil_Assault);
            transitionHostile.AddTrigger(new Trigger_Custom((TriggerSignal sig) => sacredTree == null || sacredTree.Destroyed));
            transitionHostile.AddTrigger(new Trigger_BecamePlayerEnemy());
            transitionHostile.AddPostAction(new TransitionAction_WakeAll());
            transitionHostile.AddPostAction(new TransitionAction_EndAllJobs());
            stateGraph.AddTransition(transitionHostile);

            Transition transitionTravelToHostile = new Transition(lordToil_Travel, lordToil_Assault);
            transitionTravelToHostile.AddTrigger(new Trigger_BecamePlayerEnemy());
            transitionTravelToHostile.AddTrigger(new Trigger_PawnKilled());
            transitionTravelToHostile.AddTrigger(new Trigger_Custom((TriggerSignal sig) => sacredTree == null || sacredTree.Destroyed));
            transitionTravelToHostile.AddPostAction(new TransitionAction_EndAllJobs());
            stateGraph.AddTransition(transitionTravelToHostile);
            
            return stateGraph;
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref sacredTree, "sacredTree");
        }
    }

    public class LordToil_SacredTreeWorship : LordToil
    {
        private Thing sacredTree;

        public LordToil_SacredTreeWorship(Thing sacredTree)
        {
            this.sacredTree = sacredTree;
        }

        public override void UpdateAllDuties()
        {
            if (sacredTree == null || sacredTree.Destroyed) return;

            CellRect cellRect = CellRect.CenteredOn(sacredTree.Position, 6, 6);
            SpectateRectSide preferredSpectateSide = SpectateRectSide.All;
            for (int i = 0; i < lord.ownedPawns.Count; i++)
            {
                Pawn pawn = lord.ownedPawns[i];
                if (pawn.mindState.duty == null || pawn.mindState.duty.def != DutyDefOf.Spectate || pawn.mindState.duty.spectateRect != cellRect)
                {
                    MakePawnSpectate(pawn, cellRect, preferredSpectateSide);
                }
            }
        }

        private void MakePawnSpectate(Pawn p, CellRect rect, SpectateRectSide side)
        {
            PawnDuty pawnDuty = new PawnDuty(DutyDefOf.Spectate);
            pawnDuty.spectateRect = rect;
            pawnDuty.spectateRectAllowedSides = side;
            pawnDuty.locomotion = LocomotionUrgency.Amble;
            pawnDuty.focus = sacredTree;
            p.mindState.duty = pawnDuty;
        }
    }
}
