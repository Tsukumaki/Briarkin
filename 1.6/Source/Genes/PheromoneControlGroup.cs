using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Briarkin
{
    public class PheromoneControlGroup : IExposable
    {
        public List<Pawn> thralls;
        private List<Pawn> thrallsForUI;
        public int index;
        public Gene_PheromoneSecretion gene;
        public PheromoneControlGroup() { }
        public PheromoneControlGroup(Gene_PheromoneSecretion gene, int index)
        {
            this.gene = gene;
            this.index = index;
            thralls = new List<Pawn>();
            thrallsForUI = new List<Pawn>();
        }

        public List<Pawn> ThrallsForUI => thrallsForUI;

        private void RefreshThrallsForUI()
        {
            thrallsForUI = thralls.Where(x => x.RaceProps.Humanlike).ToList();
        }

        public void ValidateThralls()
        {
            thralls ??= new List<Pawn>();
            int count = thralls.RemoveAll(x => x == null || x.Destroyed || x.Dead || x.Discarded);
            
            if (count != 0 || thrallsForUI == null)
            {
                RefreshThrallsForUI();
            }
        }

        public void AddThrall(Pawn thrall)
        {
            ValidateThralls();
            if (!thralls.Contains(thrall))
            {
                thralls.Add(thrall);
                RefreshThrallsForUI();
            }
        }

        public void RemoveThrall(Pawn thrall)
        {
            thralls.Remove(thrall);
            RefreshThrallsForUI();
        }

        public void Assign(Pawn pawn)
        {
            gene.AssignThrallToGroup(pawn, index);
        }

        public void ExposeData()
        {
            Scribe_Collections.Look(ref thralls, "thralls", LookMode.Reference);
            Scribe_Values.Look(ref index, "index", 0);
            Scribe_References.Look(ref gene, "gene");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                ValidateThralls();
            }
        }
    }
}
