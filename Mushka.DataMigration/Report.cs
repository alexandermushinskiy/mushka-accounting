using System.Text;

namespace Mushka.DataMigration;

/// <summary>Collects what happened during the run: progress lines, warnings (data copied with a note) and errors.</summary>
internal sealed class Report
{
    private const int DetailsPerCategory = 10;

    private readonly List<string> _lines = [];
    private readonly SortedDictionary<string, List<string>> _warnings = new();
    private readonly SortedDictionary<string, List<string>> _errors = new();

    public bool HasErrors => _errors.Count > 0;

    public void Info(string message)
    {
        _lines.Add(message);
        Console.WriteLine(message);
    }

    public void Warn(string category, string detail) => Add(_warnings, category, detail);

    public void Error(string category, string detail) => Add(_errors, category, detail);

    public string Render()
    {
        var text = new StringBuilder();

        foreach (var line in _lines)
        {
            text.AppendLine(line);
        }

        Append(text, "WARNINGS (data was copied, but note the details)", _warnings);
        Append(text, "ERRORS (these rows were NOT migrated, or verification failed)", _errors);

        return text.ToString();
    }

    private static void Add(IDictionary<string, List<string>> target, string category, string detail)
    {
        if (!target.TryGetValue(category, out var list))
        {
            list = [];
            target[category] = list;
        }

        list.Add(detail);
    }

    private static void Append(StringBuilder text, string title, SortedDictionary<string, List<string>> items)
    {
        text.AppendLine();
        text.AppendLine($"=== {title}: {items.Sum(i => i.Value.Count)} ===");

        foreach (var (category, details) in items)
        {
            text.AppendLine($"[{category}] x{details.Count}");

            foreach (var detail in details.Take(DetailsPerCategory))
            {
                text.AppendLine($"    - {detail}");
            }

            if (details.Count > DetailsPerCategory)
            {
                text.AppendLine($"    ... and {details.Count - DetailsPerCategory} more");
            }
        }
    }
}
