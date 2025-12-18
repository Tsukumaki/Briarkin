using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(InteractionWorker_RecruitAttempt), "Interacted")]
    public static class InteractionWorker_RecruitAttempt_Interacted_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var getStatValueInfo = AccessTools.Method(typeof(StatExtension), "GetStatValue");
            var getTameChanceInfo = AccessTools.Method(typeof(InteractionWorker_RecruitAttempt_Interacted_Patch), "GetTameChance");
            var codes = instructions.ToList();
            for (var i = 0; i < codes.Count; i++)
            {
                var code = codes[i];
                yield return code;
                if (code.opcode == OpCodes.Stloc_3 && i > 1 && codes[i - 1].Calls(getStatValueInfo))
                {
                    yield return new CodeInstruction(OpCodes.Ldloc_3);
                    yield return new CodeInstruction(OpCodes.Ldarg_1);
                    yield return new CodeInstruction(OpCodes.Ldarg_2);
                    yield return new CodeInstruction(OpCodes.Call, getTameChanceInfo);
                    yield return new CodeInstruction(OpCodes.Stloc_3);
                }
            }
        }

        public static float GetTameChance(float num, Pawn tamer, Pawn animal)
        {
            if (animal.RaceProps.Animal && animal.IsPheromoneAddictedTo(tamer, out var addiction))
            {
                num += addiction.GetAnimalTameBonus();
            }
            return num;
        }
    }
}
