namespace FieldGuide.Api.Services;

public static class MetricsCollector
{
    private static List<string> _events = new List<string>();
    private static long _totalEvents;

    public static int StepCount;

    public static void Record(string name)
    {
        _events.Add(DateTime.Now.ToString("o") + "|" + name);
        Interlocked.Increment(ref _totalEvents);

        if (name == "step_completed")
            StepCount++;
    }

    public static Dictionary<string, int> Snapshot()
    {
        var result = new Dictionary<string, int>();
        foreach (var e in _events)
        {
            var key = e.Split('|')[1];
            if (!result.ContainsKey(key))
                result[key] = 0;
            result[key]++;
        }
        result["total"] = (int)Interlocked.Read(ref _totalEvents);
        result["steps"] = StepCount;
        return result;
    }
}
