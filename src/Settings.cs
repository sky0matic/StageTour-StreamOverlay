using System.Collections.Generic;
using BepInEx.Configuration;

namespace StreamOverlay;

internal sealed class Settings
{
    public readonly ConfigEntry<bool> Enabled, PlayerNames;
    public readonly ConfigEntry<int> ClearAfter;
    public readonly ConfigEntry<string> CustomFormat, Folder;

    public Settings(ConfigFile cfg)
    {
        Enabled = cfg.Bind("General", "Enabled", true, "Write the text files. Turning this off blanks them.");
        PlayerNames = cfg.Bind("General", "PlayerNames", true, new ConfigDescription(
            "Write profile names to the player files. Off leaves them blank, for example when playing online with others.",
            null, new ConfigurationManagerAttributes { DispName = "Player Names" }));
        ClearAfter = cfg.Bind("General", "ClearAfterSeconds", 15, new ConfigDescription(
            "How long the final values stay after a finished song (seconds). Quitting a song clears them right away.",
            new AcceptableValueRange<int>(0, 120),
            new ConfigurationManagerAttributes { DispName = "Keep Final Values (s)" }, "ModSettings.Step=5"));
        var tags = new List<object> { new ConfigurationManagerAttributes { DispName = "Custom Text" } };
        tags.AddRange(SongState.VariableTags());
        CustomFormat = cfg.Bind("General", "CustomFormat", "{title} - {artist}", new ConfigDescription(
            "Text for custom.txt. Use any file's name in braces, such as {title}, {score} or {player1_accuracy}, and \\n for a new line.",
            null, tags.ToArray()));
        Folder = cfg.Bind("General", "Folder", "", new ConfigDescription(
            "Where to write the files. Empty: BepInEx/StreamOverlay. Under Proton, Linux paths start with Z:, such as Z:/home/you/overlay. Applies at the next launch.",
            null, new ConfigurationManagerAttributes { IsAdvanced = true }));
    }
}

/// <summary>
/// The BepInEx.ConfigurationManager convention for display hints, copied here (only the fields
/// used); config UIs such as Mod Settings find it by type name. No reference needed.
/// </summary>
internal sealed class ConfigurationManagerAttributes
{
    public string DispName;
    public bool? IsAdvanced;
}
