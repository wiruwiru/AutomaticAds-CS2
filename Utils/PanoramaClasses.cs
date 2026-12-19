using System.Text;

using AutomaticAds.Models.Panorama;

namespace AutomaticAds.Utils;

public static class PanoramaClasses
{
    public const string Open = "is-open";
    public const string Front = "is-front";
    public const string Back = "is-back";
    public const string HasTitle = "has-title";
    public const string HasProgress = "has-progress";
    public const int ProgressSteps = 20;

    public static string ForPosition(PanoramaPosition position) => $"pos-{ToKebabCase(position.ToString())}";

    public static string ForTheme(PanoramaTheme theme) => $"theme-{ToKebabCase(theme.ToString())}";

    public static string ForAccent(PanoramaAccent accent) => $"accent-{ToKebabCase(accent.ToString())}";

    public static string ForSize(PanoramaSize size) => $"size-{ToKebabCase(size.ToString())}";

    public static string ForProgress(int step) => $"progress-{step}";

    private static string ToKebabCase(string pascalCase)
    {
        var builder = new StringBuilder();
        foreach (char character in pascalCase)
        {
            if (char.IsUpper(character) && builder.Length > 0) builder.Append('-');
            builder.Append(char.ToLowerInvariant(character));
        }

        return builder.ToString();
    }
}
