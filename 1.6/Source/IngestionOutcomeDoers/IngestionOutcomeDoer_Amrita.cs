using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Briarkin
{
    public class IngestionOutcomeDoer_Amrita : IngestionOutcomeDoer
    {
        public override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            var injuries = GetInjuries(pawn);
            float healingLeft = 10f;
            int attempts = 0;
            while (healingLeft > 0f && injuries.Any() && attempts < 100)
            {
                attempts++;
                var injury = injuries.RandomElement();
                float healAmount = Mathf.Min(healingLeft, injury.Severity);
                injury.Heal(healAmount);
                healingLeft -= healAmount;
                injuries = GetInjuries(pawn);
            }
        }

        private static List<Hediff_Injury> GetInjuries(Pawn pawn)
        {
            return pawn.health.hediffSet.hediffs.OfType<Hediff_Injury>().Where(h => h.Severity > 0).ToList();
        }
    }
}
