using BepInEx;
using HarmonyLib;
using RoundsMod.Cards;
using UnboundLib.Cards;

namespace RoundsMod
{
    [BepInDependency("com.willis.rounds.unbound")]
    [BepInPlugin(ModId, ModName, Version)]
    [BepInProcess("Rounds.exe")]
    public class Plugin : BaseUnityPlugin
    {
        public const string ModId = "com.iseakira.rounds.roundsmod";
        public const string ModName = "RoundsMod";
        public const string Version = "0.1.0";

        private void Awake()
        {
            new Harmony(ModId).PatchAll();
        }

        private void Start()
        {
            CustomCard.BuildCard<HeavyShot>();
        }
    }
}
