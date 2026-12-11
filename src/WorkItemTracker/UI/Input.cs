using System.Globalization;
namespace WorkItemTracker.UI;
internal static class Input
{
    public static string Read(string prompt)
    {
        Console.Write(prompt);
        return (Console.ReadLine() ?? throw new EndOfStreamException()).Trim();
    }
    public static string Text(string prompt, int max)
    {
        while (true) { var s = Read(prompt); if (s.Length > 0 && s.Length <= max) return s; Console.WriteLine($"Enter 1-{max} characters."); }
    }
    public static int Number(string prompt, int min, int max = int.MaxValue)
    {
        while (true) { if (int.TryParse(Read(prompt), out var n) && n >= min && n <= max) return n; Console.WriteLine($"Enter a number from {min} to {max}."); }
    }
    public static T Choice<T>() where T : struct, Enum
    {
        foreach (var v in Enum.GetValues<T>()) Console.WriteLine($"{Convert.ToInt32(v)}. {v}");
        while (true) { if (int.TryParse(Read("Choice: "), out var n) && Enum.TryParse<T>(n.ToString(), out var v) && Enum.IsDefined(v)) return v; Console.WriteLine("Invalid choice."); }
    }
    public static DateOnly? Due()
    {
        while (true) { var s = Read("Due date (yyyy-MM-dd, blank for none): "); if (s == "") return null; if (DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) return d; Console.WriteLine("Invalid date."); }
    }
}
