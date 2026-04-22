using RimWorld;
using Verse;

namespace Briarkin
{
    [DefOf]
    public static class DefsOf
    {
        static DefsOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(DefsOf));
        }
        [MayRequireRoyalty]
        public static AbilityDef WordOfJoy;
        [MayRequireRoyalty]
        public static AbilityDef WordOfLove;
        [MayRequireRoyalty]
        public static AbilityDef WordOfTrust;
        [MayRequireRoyalty]
        public static AbilityDef WordOfInspiration;
        [MayRequireRoyalty]
        public static AbilityDef Beckon;
        public static GeneDef Bri_Photogenic;
        public static GeneDef Bri_Entwined;
        public static GeneDef Bri_ParasiticBond;
        public static GeneDef Bri_PheromoneSecretion;
        public static GeneDef Bri_GreenThumb;
        public static GeneDef Bri_Hydrophilic;
        public static GeneDef Bri_Female;
        public static GeneDef Bri_Male;
        public static HediffDef Bri_ParasiticPower;
        [DefAlias("Bri_ParasiticBond")] public static HediffDef Bri_ParasiticBondHediff;
        public static HediffDef Bri_ExcessiveBleeding;
        public static HediffDef Bri_PheromoneAddiction;
        public static HediffDef Bri_Drenched;
        public static DamageDef Bri_ScratchBleed;
        public static AbilityDef Bri_Entwine;
        public static AbilityDef Bri_Shatterspleen;
        public static ThingDef Bri_WeaversTable;
        public static ThingDef Bri_FernCurl;
        public static ThingDef Bri_BriarBulb;
        public static ThingDef Bri_SeedOfYouth;
        public static ThingDef Bri_RainCaller;
        public static ThingDef Bri_SacredTree;
        public static ThingDef Bri_Amrita;
        public static ThingDef PoluxSeed;
        public static ThingDef Apparel_HatHood;
        [MayRequireOdyssey]
        public static ThingDef ArcheanSeed;
        public static PawnKindDef Bri_Twinid;
        public static PawnKindDef Bri_BriarBeast;
        [DefAlias("Bri_ParasiticBond")] public static PawnRelationDef Bri_ParasiticBondRel;
        public static BodyPartDef Bri_TwinidWaterBubble;
        public static BodyPartDef Bri_BeastWaterBubble;
        public static XenotypeDef Bri_EntwinedThrall;
        public static XenotypeDef Bri_Briarkin;
        public static JobDef Bri_TouchSacredTree;
        public static JobDef Bri_TransformAtLocation;
        [MayRequireOdyssey]
        public static WeatherDef TorrentialRain;
        public static ThingDef DrugLab;
        public static ThingDef ElectricTailoringBench;
        public static ThingDef ElectricSmithy;
        public static ThingDef TableMachining;
        public static PawnKindDef Mercenary_Elite;
        public static WeatherDef Rain;
        [MayRequireIdeology] public static ThingDef Bri_GauranlenPod;
        [MayRequireIdeology] public static GauranlenTreeModeDef Clawer;
        public static HediffDef Bri_ParasiticEvolution;
        public static DamageDef Bri_WaterExplosion;
        [DefAlias("Bri_Entwined") ] public static HediffDef Bri_EntwineHediff;
        public static HediffDef Bri_Hearthbloom;
        public static HediffDef Bri_ArchiteExhaustion;
        public static MentalStateDef Bri_DistractedWander;
        public static ThingDef Bri_GauranlenBlossom;
        public static ThoughtDef Pretty;
        public static ThoughtDef Bri_SoakingWetWeather;
        public static ThingDef Bri_WaterBed;
        public static ThingDef Bri_Plant_CoilingVine;
        public static ThingDef Bri_Plant_PioneerClover;
        public static TerrainDef Bri_BuddingSoil;
        public static GeneDef Bri_UnnaturalBeauty;
        public static GeneDef Bri_BriarHair;
    }
}
