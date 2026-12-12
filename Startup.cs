using System;
using System.Collections.Generic;
using System.Linq;

namespace injectorfortnite;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "rujk-f885c6";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// mnmx-1652
# 999r3m
