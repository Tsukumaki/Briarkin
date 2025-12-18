using RimWorld;
using System.Linq;
using Verse;

namespace Briarkin
{
    public class ScenPart_StartingBond : ScenPart
    {
        public XenotypeDef parasiteXenotype;
        public XenotypeDef thrallXenotype;

        public override void PostMapGenerate(Map map)
        {
            if (Find.GameInitData == null) return;

            Pawn parasite = Find.GameInitData.startingAndOptionalPawns.FirstOrDefault(p => p.genes?.Xenotype == parasiteXenotype);
            Pawn thrall = Find.GameInitData.startingAndOptionalPawns.FirstOrDefault(p => p.genes?.Xenotype == thrallXenotype);
            Utils.TryFormParasiticBond(parasite, thrall);
        }
    }
}
