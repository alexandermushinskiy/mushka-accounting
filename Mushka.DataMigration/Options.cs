namespace Mushka.DataMigration;

internal sealed class Options
{
    public bool DryRun { get; private init; }

    public static Options Parse(string[] args)
    {
        var dryRun = false;

        foreach (var arg in args)
        {
            if (arg == "--dry-run")
            {
                dryRun = true;
            }
            else
            {
                throw new ArgumentException($"Unknown argument '{arg}'. The only option is --dry-run.");
            }
        }

        return new Options { DryRun = dryRun };
    }
}
