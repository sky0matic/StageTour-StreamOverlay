using System;
using System.Collections.Generic;
using RebirthClient.Gameplay;
using RebirthClient.Gameplay.Controllers;
using RebirthCommon.Engine;
using RebirthCommon.Info;
using RebirthCommon.Song;
using UnityEngine;

namespace StreamOverlay;

/// <summary>Reads the running song on the game's main thread. Never writes to the game.</summary>
internal static class GameReader
{
    private const float Interval = 0.5f; // seconds between updates; OBS rereads files once a second
    private const int MaxErrors = 5;

    private static SongState _state; // null: no song
    private static IntPtr _manager;
    private static bool _numbersRead, _finished;
    private static float _next;
    private static int _errors;

    public static void Clear()
    {
        _state = null;
        Publish();
    }

    /// <summary>Write the current values with the current settings.</summary>
    public static void Publish() => Plugin.Files?.Publish(Texts(_state));

    private static Dictionary<string, string> Texts(SongState s) =>
        SongState.ToFiles(Plugin.Settings.Enabled.Value ? s : null, Plugin.Settings.CustomFormat.Value);

    public static void Failed(Exception e)
    {
        if (_errors++ < MaxErrors) Plugin.Logger.LogError(e);
    }

    public static void Tick(GameplayManager m)
    {
        float now = Time.unscaledTime;
        if (now < _next) return;
        _next = now + Interval;

        if (_manager != m.Pointer)
        {
            SongEntry entry = m.SongEntry;
            if (entry == null) return; // still loading
            Plugin.Trace("new song: reading its info");
            _state = ReadSong(entry);
            _manager = m.Pointer;
            _numbersRead = _finished = false;
            Plugin.Trace($"song info read, length {_state.Length:0} s");
        }
        if (_state == null || _finished) return;

        if (m._songStarted) ReadNumbers(m, _state);
        Publish();
        if (m._songEndHandled)
        {
            Plugin.Trace("song finished");
            _finished = true;
            _state = null;
            Plugin.Files?.PublishLater(Texts(null), Plugin.Settings.ClearAfter.Value);
        }
    }

    /// <summary>The gameplay scene is gone. A finished song's values are already set to clear later.</summary>
    public static void SongClosed()
    {
        Plugin.Trace($"gameplay closed, song finished: {_finished}");
        _manager = IntPtr.Zero;
        if (!_finished) Clear();
    }

    private static SongState ReadSong(SongEntry entry)
    {
        SongInfo info = entry.Song;
        var s = new SongState
        {
            Title = info.Name?.Original ?? "",
            Album = info.Album?.Original ?? "",
            Year = info.Year,
            Length = info.SongLengthSeconds,
        };
        var artists = info.Artist;
        if (artists != null)
        {
            var names = new List<string>();
            for (int i = 0; i < artists.Length; i++)
                if (!string.IsNullOrEmpty(artists[i]?.Original)) names.Add(artists[i].Original);
            s.Artist = string.Join(", ", names);
        }
        return s;
    }

    private static void ReadNumbers(GameplayManager m, SongState s)
    {
        bool first = !_numbersRead;
        if (first) Plugin.Trace("reading the band's numbers");
        s.Time = m._SongTime_k__BackingField._Value_k__BackingField / 1e6;
        s.Paused = m._Paused_k__BackingField;
        s.NoScore = m.IsNoScore;
        Band band = m._band;
        if (band != null)
        {
            s.Score = band._TotalScore_k__BackingField;
            s.Streak = band._TotalStreak_k__BackingField;
            s.Stars = Finite(band._BandStars_k__BackingField);
        }

        if (first) Plugin.Trace("reading the players");
        s.Players.Clear();
        var controllers = m._controllers;
        for (int i = 0; controllers != null && i < controllers.Count; i++)
        {
            PlayerController c = controllers[i];
            if (c == null) continue;
            // One player that can't be read (leaving, reconnecting) shouldn't blank the others.
            try { s.Players.Add(ReadPlayer(c)); }
            catch (Exception e) { Failed(e); }
        }
        if (first) Plugin.Trace($"numbers read: {s.Players.Count} player(s), time {s.Time:0.0}, score {s.Score}, stars {s.Stars}");
        _numbersRead = true;
    }

    private static PlayerState ReadPlayer(PlayerController c)
    {
        var part = c._Part_k__BackingField;
        var p = new PlayerState
        {
            Name = Plugin.Settings.PlayerNames.Value ? c._Player_k__BackingField?.Profile?.Name ?? "" : "",
            Instrument = InstrumentName(part._Instrument_k__BackingField),
            Difficulty = part._Difficulty_k__BackingField == Difficulty.ExpertPlus ? "Expert+" : part._Difficulty_k__BackingField.ToString(),
        };
        EngineStats stats = c.EngineControl?.GetStats();
        if (stats == null) return p;
        p.Score = stats.Score;
        p.Streak = stats.CurrentStreak;
        p.Multiplier = Finite(stats.StreakMultiplier);
        int hit = stats.NotesHit, total = hit + stats.NotesMissed;
        if (total > 0) p.Accuracy = (double)hit / total;
        return p;
    }

    private static string InstrumentName(Instrument i) => i switch
    {
        Instrument.FiveFretGuitar => "Guitar",
        Instrument.FiveFretRhythm => "Rhythm",
        Instrument.FourLaneDrums => "Drums",
        Instrument.ProDrums => "Pro Drums",
        Instrument.FourLanePad or Instrument.FiveLanePad => "Pad",
        _ => i.ToString(),
    };

    private static float Finite(float v) => float.IsFinite(v) ? v : 0;
}
