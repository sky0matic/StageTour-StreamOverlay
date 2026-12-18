using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace StreamOverlay;

/// <summary>The running song's values. No game types here, so the text output can be tested without the game.</summary>
public sealed class SongState
{
    /// <summary>Player files always written, so an OBS source keeps working when players come and go.</summary>
    public const int PlayerSlots = 4;

    public string Title = "", Artist = "", Album = "";
    public int Year;
    /// <summary>Seconds.</summary>
    public double Time, Length;
    public bool Paused, NoScore;
    public int Score, Streak;
    public float Stars;
    public readonly List<PlayerState> Players = new();

    /// <summary>File name (without .txt) to text. With a null state every file is blank.</summary>
    public static Dictionary<string, string> ToFiles(SongState s, string customFormat)
    {
        bool on = s != null;
        s ??= new SongState();
        string score = s.NoScore ? "" : Number(s.Score);
        var v = new Dictionary<string, string>
        {
            ["title"] = s.Title,
            ["artist"] = s.Artist,
            ["album"] = s.Album,
            ["year"] = s.Year > 0 ? s.Year.ToString(CultureInfo.InvariantCulture) : "",
            ["time"] = Clock(s.Time),
            ["length"] = Clock(s.Length),
            ["time_left"] = Clock(Math.Max(0, s.Length - s.Time)),
            ["status"] = s.Paused ? "Paused" : "Playing",
            ["score"] = score,
            ["streak"] = Number(s.Streak),
            ["stars"] = s.NoScore ? "" : ((int)Math.Max(0, s.Stars)).ToString(CultureInfo.InvariantCulture),
        };
        for (int i = 0; i < PlayerSlots; i++)
        {
            PlayerState p = i < s.Players.Count ? s.Players[i] : null;
            string n = $"player{i + 1}_";
            v[n + "name"] = p?.Name ?? "";
            v[n + "instrument"] = p?.Instrument ?? "";
            v[n + "difficulty"] = p?.Difficulty ?? "";
            v[n + "score"] = p == null || s.NoScore ? "" : Number(p.Score);
            v[n + "streak"] = p == null ? "" : Number(p.Streak);
            v[n + "multiplier"] = p == null ? "" : p.Multiplier.ToString("0.##", CultureInfo.InvariantCulture) + "x";
            v[n + "accuracy"] = p == null || p.Accuracy < 0 ? "" : (p.Accuracy * 100).ToString("0.0", CultureInfo.InvariantCulture) + "%";
        }
        if (!on)
            foreach (string key in new List<string>(v.Keys)) v[key] = "";
        v["custom"] = on ? Fill(customFormat, v) : "";
        return v;
    }

    /// <summary>
    /// Tags for in-game settings screens (Mod Settings): each variable of the custom text, with a
    /// readable name and an example. Plain strings, so nothing is needed if no such mod is installed.
    /// </summary>
    public static List<string> VariableTags()
    {
        var sample = new SongState { Title = "Wonderful Night", Artist = "The Examples", Album = "First Take", Year = 1998, Time = 83, Length = 245, Score = 123456, Streak = 87, Stars = 4 };
        string[] names = { "Ann", "Ben", "Cleo", "Dan" }, parts = { "Vocals", "Guitar", "Drums", "Rhythm" };
        for (int i = 0; i < PlayerSlots; i++)
            sample.Players.Add(new PlayerState { Name = names[i], Instrument = parts[i], Difficulty = "Expert", Score = 45200 - i * 3100, Streak = 31 + i * 4, Multiplier = 4, Accuracy = 0.976 - i * 0.02 });

        var tags = new List<string> { "ModSettings.Variable=\\n|New Line| / " };
        foreach (var (key, example) in ToFiles(sample, ""))
        {
            if (key == "custom") continue;
            string name = key.StartsWith("player") ? $"Player {key[6]} {Words(key.Substring(8))}" : Words(key);
            tags.Add($"ModSettings.Variable={{{key}}}|{name}|{example}");
        }
        return tags;
    }

    /// <summary>"time_left" to "Time Left".</summary>
    private static string Words(string key) =>
        CultureInfo.InvariantCulture.TextInfo.ToTitleCase(key.Replace('_', ' '));

    /// <summary>Replaces {name} with that file's text and \n with a new line. Unknown names stay as typed.</summary>
    private static string Fill(string format, Dictionary<string, string> values)
    {
        var sb = new StringBuilder();
        format = (format ?? "").Replace("\\n", "\n");
        for (int i = 0; i < format.Length; i++)
        {
            int end = format[i] == '{' ? format.IndexOf('}', i) : -1;
            if (end > 0 && values.TryGetValue(format.Substring(i + 1, end - i - 1), out string value))
            {
                sb.Append(value);
                i = end;
            }
            else sb.Append(format[i]);
        }
        return sb.ToString();
    }

    private static string Number(int n) => n.ToString("N0", CultureInfo.InvariantCulture);

    private static string Clock(double seconds)
    {
        int s = double.IsFinite(seconds) ? (int)Math.Clamp(seconds, 0, 359999) : 0;
        return s >= 3600 ? $"{s / 3600}:{s / 60 % 60:00}:{s % 60:00}" : $"{s / 60}:{s % 60:00}";
    }
}

public sealed class PlayerState
{
    public string Name = "", Instrument = "", Difficulty = "";
    public int Score, Streak;
    public float Multiplier;
    /// <summary>0 to 1, or -1 before the first note.</summary>
    public double Accuracy = -1;
}
