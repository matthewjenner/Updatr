namespace Updatr.Core.Sources;

/// <summary>
/// Major-version lines: "stay on 10.x" while 11 is out. A version's major is its first dotted part
/// when that is a number (<c>10.0.7</c> -> 10, <c>v2.1</c> -> 2); anything else (<c>latest</c>, a
/// date-stamped tag) has no major, and no in-major update is offered for it.
/// </summary>
public static class VersionLine
{
    /// <summary>The first dotted part as a number, or null when it is not one.</summary>
    public static long? Major(string? version)
    {
        if (string.IsNullOrWhiteSpace(version))
            return null;

        string v = version.Trim().TrimStart('v', 'V');
        int end = v.IndexOfAny(['.', '-', '+']);
        return long.TryParse(end < 0 ? v : v[..end], out long major) ? major : null;
    }

    /// <summary>True when both versions have a major and it is the same one.</summary>
    public static bool SameMajor(string? a, string? b) => Major(a) is { } x && Major(b) is { } y && x == y;

    /// <summary>The newest stable version in the list, or null.</summary>
    public static string? NewestStable(IEnumerable<string> versions)
        => versions.Where(VersionComparer.IsStable).OrderBy(v => v, VersionComparer.Instance).LastOrDefault();

    /// <summary>The newest stable version newer than <paramref name="installed"/> in its major, or null.</summary>
    public static string? NewestInMajor(IEnumerable<string> versions, string installed)
        => Major(installed) is null
            ? null
            : NewestStable(versions.Where(v => SameMajor(v, installed) && VersionComparer.IsNewer(v, installed)));

    /// <summary>
    /// What <see cref="InstalledPackage.AvailableInMajor"/> holds: the newest version in the installed
    /// major, only when <paramref name="latest"/> has moved to a newer major (otherwise "latest" is
    /// already in the line and there is no second choice).
    /// </summary>
    public static string? InMajorUpdate(string installed, string? latest, IEnumerable<string> versions)
        => VersionComparer.IsNewer(latest, installed) && Major(latest) is not null && !SameMajor(latest, installed)
            ? NewestInMajor(versions, installed)
            : null;
}
