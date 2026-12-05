// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Globalization;

namespace DDT.Core;

// A DDT release as Year.Major.Build. A tag's v and a build's -pre or +commit don't make another release.
public readonly record struct ReleaseVersion(int Year, int Major, int Build) : IComparable<ReleaseVersion>
{
    public static bool operator <(ReleaseVersion left, ReleaseVersion right) => left.CompareTo(right) < 0;

    public static bool operator >(ReleaseVersion left, ReleaseVersion right) => left.CompareTo(right) > 0;

    public static bool operator <=(ReleaseVersion left, ReleaseVersion right) => left.CompareTo(right) <= 0;

    public static bool operator >=(ReleaseVersion left, ReleaseVersion right) => left.CompareTo(right) >= 0;

    public static bool TryParse(string? text, out ReleaseVersion version)
    {
        version = default;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string release = text.Trim();
        release = release.StartsWith('v') || release.StartsWith('V') ? release[1..] : release;
        int suffix = release.IndexOfAny(['-', '+']);
        string[] parts = (suffix < 0 ? release : release[..suffix]).Split('.');

        if (parts.Length != 3 || !Number(parts[0], out int year) || !Number(parts[1], out int major) || !Number(parts[2], out int build))
        {
            return false;
        }

        version = new ReleaseVersion(year, major, build);

        return true;
    }

    public int CompareTo(ReleaseVersion other) =>
        Year != other.Year ? Year.CompareTo(other.Year)
        : Major != other.Major ? Major.CompareTo(other.Major)
        : Build.CompareTo(other.Build);

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Year}.{Major}.{Build}");

    private static bool Number(string part, out int value) =>
        int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out value);
}
