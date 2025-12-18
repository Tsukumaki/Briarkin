using System.Collections.Generic;
using Verse;

namespace Briarkin
{
    public class PheromoneControlGroup : IExposable
    {
        public List<Pawn> thralls;
        public int index;
        public Gene_PheromoneSecretion gene;
        public PheromoneControlGroup() { }
        public PheromoneControlGroup(Gene_PheromoneSecretion gene, int index)
        {
            this.gene = gene;
            this.index = index;
            thralls = new List<Pawn>();
        }

        public void ValidateThralls()
        {
            thralls ??= new List<Pawn>();
            thralls.RemoveAll(x => x == null || x.Destroyed || x.Dead || x.Discarded);
        }

        public void AddThrall(Pawn thrall)
        {
            ValidateThralls();
            if (!thralls.Contains(thrall))
            {
                thralls.Add(thrall);
            }
        }

        public void RemoveThrall(Pawn thrall)
        {
            thralls.Remove(thrall);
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
