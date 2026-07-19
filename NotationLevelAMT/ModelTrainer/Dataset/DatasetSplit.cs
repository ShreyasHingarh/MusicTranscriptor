namespace ModelTrainer.Dataset;

public sealed class DatasetSplit
{
    public IReadOnlyList<TrainingExample> Training { get; }
    public IReadOnlyList<TrainingExample> Validation { get; }
    public IReadOnlyList<TrainingExample> Test { get; }

    public DatasetSplit(
        IReadOnlyList<TrainingExample> training,
        IReadOnlyList<TrainingExample> validation,
        IReadOnlyList<TrainingExample>? test = null)
    {
        Training = training;
        Validation = validation;
        Test = test ?? validation;
    }
}

public static class DatasetSplitter
{
    public static DatasetSplit Split(
        IReadOnlyList<TrainingExample> examples,
        double validationFraction,
        double testFraction,
        int seed)
    {
        if (examples.Count == 0)
            throw new InvalidOperationException("No training examples were built.");

        validationFraction = Math.Clamp(validationFraction, 0.05, 0.35);
        testFraction = Math.Clamp(testFraction, 0.05, 0.35);
        if (validationFraction + testFraction > 0.7)
            throw new ArgumentOutOfRangeException(nameof(validationFraction), "Validation and test fractions leave too little training data.");

        var training = new List<TrainingExample>();
        var validation = new List<TrainingExample>();
        var test = new List<TrainingExample>();
        var rng = new Random(seed);

        foreach (var category in examples.GroupBy(example => example.Category, StringComparer.OrdinalIgnoreCase))
        {
            var groups = category
                .GroupBy(example => GroupKey(example.Name), StringComparer.OrdinalIgnoreCase)
                .OrderBy(_ => rng.Next())
                .ToArray();

            var testGroups = groups.Length >= 3 ? Math.Max(1, (int)Math.Round(groups.Length * testFraction)) : 0;
            var validationGroups = groups.Length >= 3 ? Math.Max(1, (int)Math.Round(groups.Length * validationFraction)) : 0;
            while (testGroups + validationGroups >= groups.Length && validationGroups > 0)
                validationGroups--;
            while (testGroups + validationGroups >= groups.Length && testGroups > 0)
                testGroups--;

            foreach (var example in groups.Take(testGroups).SelectMany(group => group))
                test.Add(example);
            foreach (var example in groups.Skip(testGroups).Take(validationGroups).SelectMany(group => group))
                validation.Add(example);
            foreach (var example in groups.Skip(testGroups + validationGroups).SelectMany(group => group))
                training.Add(example);
        }

        if (validation.Count == 0)
            validation.Add(training[^1]);
        if (test.Count == 0)
            test.Add(validation[^1]);

        return new DatasetSplit(training, validation, test);
    }

    private static string GroupKey(string name)
    {
        var separator = name.LastIndexOf('-');
        return separator > 0 && int.TryParse(name[(separator + 1)..], out _)
            ? name[..separator]
            : name;
    }
}
