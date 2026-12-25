using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;


namespace ElysiaPlugin;

[BepInPlugin(GUID, NAME, VERSION)]
[BepInDependency("Lethe", (BepInDependency.DependencyFlags)1)]
public class ElysiaMain : BasePlugin
{
    public const string GUID = $"{AUTHOR}.{NAME}";
    public const string NAME = "Elysia";
    public const string VERSION = "1.0.0";
    public const string AUTHOR = "Froggo";
    public static ManualLogSource Logg;

    public override void Load()
    {
        ElysiaMain.Logg = new ManualLogSource("xFroggoElysia");
        BepInEx.Logging.Logger.Sources.Add(ElysiaMain.Logg);
        Harmony harmony = new Harmony("xFroggoElysia");
        ElysiaIroSPPatch.Setup(harmony);
        RachamielEgoGift.Setup(harmony);

    }
}
