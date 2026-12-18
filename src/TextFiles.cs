using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace StreamOverlay;

/// <summary>
/// Keeps a folder of small text files up to date, for OBS "read from file" text sources. Writes on
/// a background thread so a slow disk can't stutter the game, and only the files that changed.
/// </summary>
public sealed class TextFiles : IDisposable
{
    private static readonly UTF8Encoding Utf8 = new(false);

    private readonly object _lock = new();
    private readonly Dictionary<string, string> _written = new();
    private readonly Action<string> _warn;
    private readonly Timer _timer;
    private readonly int _intervalMs;
    private Dictionary<string, string> _latest;
    private Dictionary<string, string> _later;
    private DateTime _laterAt;
    private string _lastError;
    private bool _disposed;

    public string Folder { get; }

    public TextFiles(string folder, Action<string> warn, int intervalMs = 500)
    {
        Folder = folder;
        _warn = warn;
        _intervalMs = intervalMs;
        Directory.CreateDirectory(folder);
        _timer = new Timer(_ => Tick(), null, intervalMs, Timeout.Infinite);
    }

    /// <summary>The texts to show from now on. Cancels a pending PublishLater.</summary>
    public void Publish(Dictionary<string, string> texts)
    {
        lock (_lock) { _latest = texts; _later = null; }
    }

    /// <summary>Switch to these texts after a delay, unless something else is published first.</summary>
    public void PublishLater(Dictionary<string, string> texts, double seconds)
    {
        lock (_lock) { _later = texts; _laterAt = DateTime.UtcNow.AddSeconds(seconds); }
    }

    private void Tick()
    {
        try
        {
            Dictionary<string, string> texts;
            lock (_lock)
            {
                if (_later != null && DateTime.UtcNow >= _laterAt) { _latest = _later; _later = null; }
                texts = _latest;
            }
            if (texts != null) WriteChanged(texts);
        }
        finally
        {
            lock (_lock) if (!_disposed) _timer.Change(_intervalMs, Timeout.Infinite);
        }
    }

    private void WriteChanged(Dictionary<string, string> texts)
    {
        string error = null;
        foreach (var (name, text) in texts)
        {
            if (_written.TryGetValue(name, out string old) && old == text) continue;
            string path = Path.Combine(Folder, name + ".txt"), temp = path + ".tmp";
            try
            {
                // Replace the file in one step, so OBS never reads half a value.
                File.WriteAllText(temp, text, Utf8);
                File.Move(temp, path, overwrite: true);
                _written[name] = text;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                error = $"Couldn't write {path}: {e.Message}"; // busy or not allowed: try again next time
            }
        }
        if (error != null && error != _lastError) _warn(error);
        _lastError = error;
    }

    public void Dispose()
    {
        lock (_lock) { _disposed = true; _timer.Dispose(); }
    }
}
