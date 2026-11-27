using Compass.Core;
using Compass.Core.Analysis;
using Compass.Core.Reporting;
using Compass.Core.Rules;

return CompassCommand.Run(args);

/// <summary>
/// Command-line entry point. Progress goes to stderr so that the report on
/// stdout can be piped or redirected cleanly.
/// </summary>
internal static class CompassCommand
{
    private const int Success = 0;
    private const int UsageError = 1;
    private const int ThresholdReached = 2;

    public static int Run(string[] args)
    {
        CommandOptions options;
        try
        {
            options = CommandOptions.Parse(args);
        }
        catch (UsageException ex)
        {
            Console.Error.WriteLine("error: " + ex.Message);
            Console.Error.WriteLine("Run 'compass --help' for usage.");
            return UsageError;
        }

        if (options.ShowHelp)
        {
            PrintHelp();
            return Success;
        }

        if (options.ShowVersion)
        {
            Console.WriteLine(CompassInfo.Version);
            return Success;
        }

        var scanner = SolutionScanner.CreateDefault();

        if (options.ListRules)
        {
            PrintRules(scanner.Rules);
            return Success;
        }

        if (options.Path is null)
        {
            PrintHelp();
            return UsageError;
        }

        if (!Directory.Exists(options.Path))
        {
            Console.Error.WriteLine("error: path not found: " + options.Path);
            return UsageError;
        }

        Log(options, "Scanning " + Path.GetFullPath(options.Path) + " ...");
        var context = AnalysisContext.Create(options.Path);
        var result = scanner.Scan(context);

        var markdown = new MarkdownReportWriter().Write(result, scanner.Rules);
        if (options.MarkdownFile is not null)
        {
            WriteFile(options.MarkdownFile, markdown);
            Log(options, "Report written to " + options.MarkdownFile);
        }
        else if (!options.Quiet)
        {
            Console.WriteLine(markdown);
        }

        if (options.JsonFile is not null)
        {
            WriteFile(options.JsonFile, new JsonReportWriter().Write(result, scanner.Rules));
            Log(options, "JSON report written to " + options.JsonFile);
        }

        if (options.AdrDirectory is not null)
        {
            var written = new AdrDraftWriter().Write(result, scanner.Rules, options.AdrDirectory);
            Log(options, written + " draft ADR(s) written to " + options.AdrDirectory);
        }

        Log(options,
            "Findings: " + result.Findings.Count
            + " (" + result.Count(Severity.Blocker) + " blocker, "
            + result.Count(Severity.Rework) + " rework, "
            + result.Count(Severity.Info) + " info)");

        foreach (var error in result.Errors)
        {
            Console.Error.WriteLine("warning: rule " + error.RuleId + " failed: " + error.Message);
        }

        if (options.FailOn is { } threshold && result.Findings.Any(f => f.Severity >= threshold))
        {
            return ThresholdReached;
        }

        return Success;
    }

    private static void WriteFile(string path, string content)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(path, content);
    }

    private static void Log(CommandOptions options, string message)
    {
        if (!options.Quiet)
        {
            Console.Error.WriteLine(message);
        }
    }

    private static void PrintHelp()
    {
        Console.WriteLine(CompassInfo.ProductName + " " + CompassInfo.Version);
        Console.WriteLine("Migration readiness scanner for Sitecore XP/XM solutions moving to SitecoreAI.");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  compass <path> [options]");
        Console.WriteLine("  compass --list-rules");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  -o, --out <file>       Write the Markdown report to a file instead of stdout");
        Console.WriteLine("      --json <file>      Also write a JSON report with every finding");
        Console.WriteLine("      --adr <directory>  Also write one draft ADR per decision area");
        Console.WriteLine("      --fail-on <level>  Exit with code 2 when a finding reaches this level:");
        Console.WriteLine("                         blocker (default), rework, info or never");
        Console.WriteLine("  -q, --quiet            No progress output, no report on stdout");
        Console.WriteLine("      --list-rules       Print the rule catalogue and exit");
        Console.WriteLine("      --version          Print the version and exit");
        Console.WriteLine("  -h, --help             Print this help and exit");
        Console.WriteLine();
        Console.WriteLine("Exit codes: 0 success, 1 usage error, 2 --fail-on threshold reached.");
    }

    private static void PrintRules(IReadOnlyList<IRule> rules)
    {
        foreach (var rule in rules)
        {
            var d = rule.Descriptor;
            Console.WriteLine(d.Id + "  " + d.DefaultSeverity.ToString().PadRight(7) + "  "
                + d.Area.DisplayName() + ": " + d.Title);
        }
    }
}

internal sealed class UsageException : Exception
{
    public UsageException(string message) : base(message)
    {
    }
}

internal sealed class CommandOptions
{
    public string? Path { get; private set; }
    public string? MarkdownFile { get; private set; }
    public string? JsonFile { get; private set; }
    public string? AdrDirectory { get; private set; }
    public Severity? FailOn { get; private set; } = Severity.Blocker;
    public bool Quiet { get; private set; }
    public bool ShowHelp { get; private set; }
    public bool ShowVersion { get; private set; }
    public bool ListRules { get; private set; }

    public static CommandOptions Parse(IReadOnlyList<string> args)
    {
        var options = new CommandOptions();

        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "-h":
                case "--help":
                    options.ShowHelp = true;
                    break;
                case "--version":
                    options.ShowVersion = true;
                    break;
                case "--list-rules":
                    options.ListRules = true;
                    break;
                case "-q":
                case "--quiet":
                    options.Quiet = true;
                    break;
                case "-o":
                case "--out":
                    options.MarkdownFile = Value(args, ref i);
                    break;
                case "--json":
                    options.JsonFile = Value(args, ref i);
                    break;
                case "--adr":
                    options.AdrDirectory = Value(args, ref i);
                    break;
                case "--fail-on":
                    options.FailOn = ParseLevel(Value(args, ref i));
                    break;
                default:
                    if (arg.StartsWith('-'))
                    {
                        throw new UsageException("unknown option '" + arg + "'");
                    }

                    if (options.Path is not null)
                    {
                        throw new UsageException("only one path can be scanned at a time");
                    }

                    options.Path = arg;
                    break;
            }
        }

        return options;
    }

    private static string Value(IReadOnlyList<string> args, ref int i)
    {
        if (i + 1 >= args.Count || args[i + 1].StartsWith('-'))
        {
            throw new UsageException("option '" + args[i] + "' needs a value");
        }

        i++;
        return args[i];
    }

    private static Severity? ParseLevel(string value)
    {
        return value.ToLowerInvariant() switch
        {
            "blocker" => Severity.Blocker,
            "rework" => Severity.Rework,
            "info" => Severity.Info,
            "never" => null,
            _ => throw new UsageException("--fail-on expects blocker, rework, info or never")
        };
    }
}
