namespace ModelTrainer.Dataset;

public sealed record WavMidiPair(string WavPath, string MidiPath, string Category, string Name);

public static class JazzNetDatasetDiscovery
{
    public static IReadOnlyList<WavMidiPair> Discover(string dataRoot, int maxExamples)
    {
        if (!Directory.Exists(dataRoot))
            throw new DirectoryNotFoundException($"Dataset folder not found: {Path.GetFullPath(dataRoot)}");

        var root = Path.GetFullPath(dataRoot);
        var midiRoot = Path.Combine(root, "midi", "midi");
        var midiByStem = Directory.Exists(midiRoot)
            ? Directory.EnumerateFiles(midiRoot, "*.mid", SearchOption.AllDirectories)
                .GroupBy(path => Path.GetFileNameWithoutExtension(path), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var pairs = new List<WavMidiPair>();
        foreach (var wavPath in Directory.EnumerateFiles(root, "*.wav", SearchOption.AllDirectories).OrderBy(StableHash).ThenBy(p => p, StringComparer.OrdinalIgnoreCase))
        {
            if (IsUnderDirectory(wavPath, midiRoot))
                continue;

            var stem = Path.GetFileNameWithoutExtension(wavPath);
            var midiPath = FindMatchingMidi(root, midiRoot, wavPath, stem, midiByStem);
            if (midiPath == null)
                continue;

            pairs.Add(new WavMidiPair(wavPath, midiPath, GetCategory(root, wavPath), stem));
        }

        var selected = maxExamples > 0 && pairs.Count > maxExamples
            ? TakeCategoryBalanced(pairs, maxExamples)
            : pairs;
        Console.WriteLine($"Discovered {pairs.Count} paired WAV/MIDI examples; selected {selected.Count}.");
        return selected;
    }

    private static IReadOnlyList<WavMidiPair> TakeCategoryBalanced(IReadOnlyList<WavMidiPair> pairs, int maximum)
    {
        var categories = pairs
            .GroupBy(pair => $"{pair.Category}|{PitchBucket(pair.Name)}", StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.ToArray())
            .ToArray();
        var selected = new List<WavMidiPair>(maximum);
        var index = 0;
        while (selected.Count < maximum)
        {
            var added = false;
            foreach (var category in categories)
            {
                if (index >= category.Length || selected.Count >= maximum)
                    continue;
                selected.Add(category[index]);
                added = true;
            }
            if (!added)
                break;
            index++;
        }
        return selected;
    }

    private static string PitchBucket(string name)
    {
        var separator = name.IndexOf('-');
        if (separator <= 0 || separator + 1 >= name.Length)
            return "unknown";
        var octave = name[separator + 1];
        return char.IsDigit(octave) ? name[..separator] + octave : "unknown";
    }
    private static int StableHash(string value)
    {
        unchecked
        {
            var hash = 23;
            foreach (var ch in value.ToUpperInvariant())
                hash = hash * 31 + ch;
            return hash & int.MaxValue;
        }
    }

    private static string? FindMatchingMidi(string root, string midiRoot, string wavPath, string stem, IReadOnlyDictionary<string, string> midiByStem)
    {
        if (midiByStem.TryGetValue(stem, out var byStem))
            return byStem;

        if (!Directory.Exists(midiRoot))
            return null;

        var relative = Path.GetRelativePath(root, wavPath);
        var parts = relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (parts.Length >= 3 && string.Equals(parts[0], parts[1], StringComparison.OrdinalIgnoreCase))
        {
            var trimmed = Path.Combine(parts.Take(1).Concat(parts.Skip(2)).ToArray());
            var candidate = Path.Combine(midiRoot, Path.ChangeExtension(trimmed, ".mid"));
            if (File.Exists(candidate))
                return candidate;
        }

        var direct = Path.Combine(midiRoot, Path.ChangeExtension(relative, ".mid"));
        return File.Exists(direct) ? direct : null;
    }

    private static string GetCategory(string root, string wavPath)
    {
        var relative = Path.GetRelativePath(root, wavPath);
        var first = relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).FirstOrDefault();
        return first ?? "unknown";
    }

    private static bool IsUnderDirectory(string path, string directory)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
            return false;

        var fullPath = Path.GetFullPath(path);
        var fullDirectory = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        return fullPath.StartsWith(fullDirectory, StringComparison.OrdinalIgnoreCase);
    }
}



