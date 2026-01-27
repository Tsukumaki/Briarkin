using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace Briarkin
{
    [HarmonyPatch(typeof(Ability), nameof(Ability.GizmoDisabled))]
    public static class Ability_GizmoDisabled_Patch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> codeInstructions, MethodBase baseMethod)
        {
            var patched = false;
            var codes = codeInstructions.ToList();
            for (var i = 0; i < codes.Count; i++)
            {
                var codeInstruction = codes[i];
                bool shouldPatch = codeInstruction.Calls(AccessTools.PropertyGetter(typeof(Pawn), "Downed"));

                yield return codeInstruction;

                if (shouldPatch)
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(Ability_GizmoDisabled_Patch), nameof(OverrideDownedCheck)));
                    patched = true;
                }
            }

            if (!patched)
                Log.Error($"[Briarkin] Error patching Ability.GizmoDisabled - couldn't patch Downed check in {baseMethod.DeclaringType?.Namespace}.{baseMethod.DeclaringType?.Name}:{baseMethod.Name}");
        }

        public static bool OverrideDownedCheck(bool result, Ability instance)
        {
            if (result && instance.def == DefsOf.Bri_Shatterspleen && instance.pawn.Downed)
            {
                return false;
            }
            return result;
        }
    }
}
