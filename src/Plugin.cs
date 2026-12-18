using System;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace StreamOverlay;

[BepInPlugin(Guid, Name, Version)]
public sealed class Plugin : BasePlugin
{
    public const string Guid = "community.stagetour.streamoverlay";
    public const string Name = "Stream Overlay";
    public const string Version = "0.1.0";

    internal static ManualLogSource Logger;
    internal static Settings Settings;
    internal static TextFiles Files;
    private static int _traced;

    public override void Load()
    {
        Logger = Log;
        Settings = new Settings(Config);

        string folder = Settings.Folder.Value.Trim();
        if (folder.Length == 0) folder = Path.Combine(Paths.BepInExRootPath, "StreamOverlay");
        try { Files = new TextFiles(folder, m => Logger.LogWarning(m)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Log.LogError($"Can't use the folder {folder}: {e.Message}");
            return;
        }
        GameReader.Clear(); // creates every file, and removes text left from a crash mid-song
        Config.SettingChanged += (_, _) => GameReader.Publish();

        new Harmony(Guid).PatchAll(typeof(Patches));
        Log.LogInfo($"{Name} {Version} loaded, writing to {folder}");
    }

    /// <summary>Step-by-step log of new game accesses, so a crash shows the last step reached.</summary>
    internal static void Trace(string message)
    {
        if (_traced++ < 100) Logger.LogInfo($"[trace] {message}");
    }
}
