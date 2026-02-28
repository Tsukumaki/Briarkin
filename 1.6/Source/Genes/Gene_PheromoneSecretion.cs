using System.Collections.Generic;
using Verse;

namespace Briarkin
{
    public class Gene_PheromoneSecretion : Gene
    {
        private List<PheromoneControlGroup> controlGroups;

        public List<PheromoneControlGroup> ControlGroups => controlGroups;

        public override void PostAdd()
        {
            base.PostAdd();
            InitializeGroups();
        }

        private void InitializeGroups()
        {
            if (controlGroups == null)
            {
                controlGroups = new List<PheromoneControlGroup>();
                for (int i = 0; i < 5; i++)
                {
                    controlGroups.Add(new PheromoneControlGroup(this, i));
                }
            }
        }
        public void RegisterThrall(Pawn thrall)
        {
            InitializeGroups();
            bool alreadyAssigned = false;
            foreach(var g in controlGroups)
            {
                if (g.thralls.Contains(thrall)) alreadyAssigned = true;
            }

            if (!alreadyAssigned)
            {
                controlGroups[0].AddThrall(thrall);
            }
        }
        public void AssignThrallToGroup(Pawn thrall, int groupIndex)
        {
            foreach (var g in controlGroups) g.RemoveThrall(thrall);
            if (groupIndex >= 0 && groupIndex < controlGroups.Count)
            {
                controlGroups[groupIndex].AddThrall(thrall);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref controlGroups, "controlGroups", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                InitializeGroups();
                if (controlGroups != null)
                {
                    foreach (var group in controlGroups)
                    {
                        group.gene = this;
                    }
                }
            }
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            if (pawn.IsColonistPlayerControlled)
            {
                foreach (var group in controlGroups)
                {
                    if (group.thralls.Any())
                    {
                        yield return new Gizmo_PheromoneGroup(group);
                    }
                }
            }
        }
    }
}
