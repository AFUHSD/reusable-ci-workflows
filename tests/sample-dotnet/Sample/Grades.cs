namespace Sample;

/// <summary>A deliberately small piece of logic, so the library's CI has a real build and a real test to run.</summary>
public static class Grades
{
    /// <summary>"09" becomes "9": the label a person reads, from a value stored with a leading zero.</summary>
    public static string Label(string stored)
    {
        ArgumentNullException.ThrowIfNull(stored);
        var trimmed = stored.Trim().TrimStart('0');
        return trimmed.Length == 0 ? "0" : trimmed;
    }
}
