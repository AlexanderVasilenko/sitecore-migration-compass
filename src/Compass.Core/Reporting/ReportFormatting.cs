using Compass.Core.Analysis;
using Compass.Core.Rules;

namespace Compass.Core.Reporting;

internal static class ReportFormatting
{
    /// <summary>Keeps table cells readable: one line, pipes escaped, length capped.</summary>
    public static string Cell(string value, int maxLength = 100)
    {
        var flat = value.Replace("\r", " ").Replace("\n", " ").Trim();
        if (flat.Length > maxLength)
        {
            flat = flat[..(maxLength - 3)] + "...";
        }

        return flat.Replace("|", "\\|");
    }

    /// <summary>Inline code for a table cell. Backticks would end the span early.</summary>
    public static string Code(string value, int maxLength = 100)
    {
        return "`" + Cell(value.Replace('`', '\''), maxLength) + "`";
    }

    /// <summary>"src/Feature/Search/Service.cs:42", or just the path for file-level findings.</summary>
    public static string Location(AnalysisContext context, Finding finding)
    {
        var relative = context.RelativePath(finding.FilePath);
        if (relative == ".")
        {
            return "(solution)";
        }

        return finding.Line > 0 ? relative + ":" + finding.Line : relative;
    }

    public static string Plural(int count, string singular, string plural)
    {
        return count + " " + (count == 1 ? singular : plural);
    }

    /// <summary>The scanned folder's name. Absolute paths stay out of reports that get shared.</summary>
    public static string ScanName(AnalysisContext context)
    {
        var name = Path.GetFileName(context.RootPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        return string.IsNullOrEmpty(name) ? context.RootPath : name;
    }

    /// <summary>Areas with the most severe findings first.</summary>
    public static IEnumerable<IGrouping<DecisionArea, Finding>> AreasBySeverity(IEnumerable<Finding> findings)
    {
        return findings
            .GroupBy(f => f.Area)
            .OrderByDescending(g => g.Count(f => f.Severity == Severity.Blocker))
            .ThenByDescending(g => g.Count(f => f.Severity == Severity.Rework))
            .ThenByDescending(g => g.Count(f => f.Severity == Severity.Info))
            .ThenBy(g => g.Key);
    }
}
