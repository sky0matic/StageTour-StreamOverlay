using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using StreamOverlay;

int failed = 0;
void Check(string what, object got, object want)
{
    bool ok = Equals(got, want);
    if (!ok) failed++;
    Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {what}{(ok ? "" : $": got [{got}], want [{want}]")}");
}
void WaitFor(Func<bool> condition)
{
    for (int i = 0; i < 300 && !condition(); i++) Thread.Sleep(10);
}

var song = new SongState { Title = "Café {score}", Artist = "Band, Other", Year = 1999, Time = 61.9, Length = 245, Score = 1234567, Streak = 1042, Stars = 4.7f };
song.Players.Add(new PlayerState { Name = "Ann", Instrument = "Vocals", Difficulty = "Expert", Score = 5000, Multiplier = 4, Accuracy = 0.9756 });
var f = SongState.ToFiles(song, "{title} | {score}\\n{nope} {player1_accuracy} {");
Check("time", f["time"], "1:01");
Check("time left", f["time_left"], "3:03");
Check("score", f["score"], "1,234,567");
Check("stars", f["stars"], "4");
Check("accuracy", f["player1_accuracy"], "97.6%");
Check("multiplier", f["player1_multiplier"], "4x");
Check("empty player slot", f["player2_score"], "");
Check("custom: fills once, keeps unknown names", f["custom"], "Café {score} | 1,234,567\n{nope} 97.6% {");
song.NoScore = true;
Check("no-score mode hides score", SongState.ToFiles(song, "")["score"], "");
song.NoScore = false;

var blank = SongState.ToFiles(null, "{title} - {artist}");
Check("no song: same files", blank.Count, f.Count);
Check("no song: all blank", string.Concat(blank.Values), "");

var tags = SongState.VariableTags();
Check("a tag for every file except custom, plus new line", tags.Count, f.Count);
Check("new line tag", tags[0], "ModSettings.Variable=\\n|New Line| / ");
Check("song tag", tags[1], "ModSettings.Variable={title}|Title|Wonderful Night");
Check("words", tags.Contains("ModSettings.Variable={time_left}|Time Left|2:42"), true);
Check("player tag", tags.Contains("ModSettings.Variable={player1_accuracy}|Player 1 Accuracy|97.6%"), true);

string dir = Directory.CreateTempSubdirectory("overlay-test").FullName;
string Read(string name) { try { return File.ReadAllText(Path.Combine(dir, name + ".txt")); } catch (IOException) { return null; } }
var warnings = new List<string>();
using (var files = new TextFiles(dir, warnings.Add, 20))
{
    files.Publish(f);
    WaitFor(() => Read("custom") != null);
    Check("file content", Read("title"), "Café {score}");
    Check("no byte order mark", File.ReadAllBytes(Path.Combine(dir, "title.txt"))[0], (byte)'C');
    DateTime stamp = File.GetLastWriteTimeUtc(Path.Combine(dir, "title.txt"));
    song.Score = 5;
    files.Publish(SongState.ToFiles(song, ""));
    WaitFor(() => Read("custom") == "");
    Check("changed value", Read("score"), "5");
    Check("unchanged file not rewritten", File.GetLastWriteTimeUtc(Path.Combine(dir, "title.txt")), stamp);

    files.PublishLater(blank, 0.3);
    Thread.Sleep(100);
    Check("final values stay", Read("score"), "5");
    WaitFor(() => Read("player1_name") == "" && Read("score") == "");
    Check("then clear", Read("score"), "");

    files.PublishLater(blank, 0.1);
    files.Publish(f);
    Thread.Sleep(300);
    Check("a new song cancels clearing", Read("score"), "1,234,567");
}
Check("no temp files left", Directory.GetFiles(dir, "*.tmp").Length, 0);
Check("no warnings", warnings.Count, 0);
Directory.Delete(dir, true);
Console.WriteLine(failed == 0 ? "All passed" : $"{failed} failed");
return failed;
