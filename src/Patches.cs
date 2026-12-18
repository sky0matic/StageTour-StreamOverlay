using System;
using HarmonyLib;
using RebirthClient.Gameplay;

namespace StreamOverlay;

/// <summary>
/// Only parameterless GameplayManager methods: patches on methods with struct parameters crash the
/// game, and both have their own code in the Windows build (see docs/research.md). Each patch
/// catches its own exceptions, since one escaping into native code would crash the game.
/// </summary>
internal static class Patches
{
    [HarmonyPatch(typeof(GameplayManager), nameof(GameplayManager.Update))]
    [HarmonyPostfix]
    private static void Update_Postfix(GameplayManager __instance)
    {
        try { GameReader.Tick(__instance); }
        catch (Exception e) { GameReader.Failed(e); }
    }

    [HarmonyPatch(typeof(GameplayManager), nameof(GameplayManager.OnDestroy))]
    [HarmonyPostfix]
    private static void OnDestroy_Postfix()
    {
        try { GameReader.SongClosed(); }
        catch (Exception e) { GameReader.Failed(e); }
    }
}
