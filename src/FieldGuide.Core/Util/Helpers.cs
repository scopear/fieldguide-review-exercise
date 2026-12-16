using System.Text.Json;
using FieldGuide.Core.Domain;

namespace FieldGuide.Core.Util;

public static class Helpers
{
    public static bool IsEmpty(string s)
    {
        if (s == null) return true;
        if (s == "") return true;
        if (s.Trim() == "") return true;
        return false;
    }

    public static bool IsValidEmail(string email)
    {
        return email.Contains("@");
    }

    public static string ToJson(object o)
    {
        return JsonSerializer.Serialize(o);
    }

    public static T FromJson<T>(string s)
    {
        return JsonSerializer.Deserialize<T>(s)!;
    }

    public static string GetDataFolder()
    {
        var path = "C:\\FieldGuide\\evidence";
        if (!Directory.Exists(path))
        {
            path = Path.Combine(Directory.GetCurrentDirectory(), "evidence");
        }
        Directory.CreateDirectory(path);
        return path;
    }

    public static string FormatDate(DateTime d)
    {
        return d.ToString("MM/dd/yyyy hh:mm");
    }

    public static double CalcProgress(Session s)
    {
        double progress = 0;
        var required = s.Procedure.Steps.Where(x => x.IsRequired).ToList();
        foreach (var step in required)
        {
            if (s.Results.Any(r => r.StepId == step.Id && r.Passed))
            {
                progress += 1.0 / required.Count;
            }
        }
        return progress;
    }
}
