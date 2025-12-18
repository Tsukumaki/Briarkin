using HarmonyLib;
using Verse;

namespace Briarkin
{
    public class BriarkinMod : Mod
    {
        public BriarkinMod(ModContentPack pack) : base(pack)
        {
            new Harmony("BriarkinMod").PatchAll();
        }
    }
}