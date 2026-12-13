using System;
using System.Diagnostics.CodeAnalysis;

namespace TianWen.DAL;

/// <summary>
/// Maps camera product names to sensor DIE names (e.g. "ZWO ASI533MC Pro" gives "IMX533"). The values
/// are die names, the same thing a live frame records in its SENSOR card. Camera SDKs only expose
/// product names, so the die is kept here; the SDK bindings ZWOptical.SDK, QHYCCD.SDK, SVBony.SDK and
/// ToupTek.SDK call <see cref="TryGetSensorModel(string, out string?)"/> to fill SensorModel. New entries
/// are added as camera models are released.
/// <para>
/// Rules for the table: the longest matching key wins, so a more specific key beats a shorter one
/// whatever the order they are written in. A key is lowercase ASCII letters and digits, because
/// normalisation yields nothing else. A key must not be a bare word that sits inside another
/// product's name ("ares" is inside "Antares").
/// </para>
/// </summary>
public static class SensorModelNames
{
    /// <summary>
    /// Entries as (normalised product-name key, die name), sorted once at type init by key length
    /// descending, ties by ordinal key, so the first containing key is the longest.
    /// </summary>
    internal static readonly (string Key, string Die)[] Entries = Sort(new (string Key, string Die)[]
    {
        // ZWO / ASI
        ("asi120", "AR0130"),
        ("asi174", "IMX174"),
        ("asi178", "IMX178"),
        ("asi183", "IMX183"),
        ("asi224", "IMX224"),
        ("asi2600", "IMX571"),
        ("asi290", "IMX290"),
        ("asi294", "IMX492"),
        ("asi385", "IMX385"),
        ("asi432", "IMX432"),
        ("asi462", "IMX462"),
        ("asi482", "IMX482"),
        ("asi533", "IMX533"),
        ("asi585", "IMX585"),
        ("asi6200", "IMX455"),
        ("asi662", "IMX662"),
        ("asi664", "IMX664"),
        ("asi676", "IMX676"),
        ("asi678", "IMX678"),
        ("asi715", "IMX715"),
        ("asi220", "IMX662"), // ASI220 shares IMX662
        ("asi2400", "IMX410"),
        // QHY
        ("qhy183", "IMX183"),
        ("qhy268", "IMX571"),
        ("qhy294", "IMX492"),
        ("qhy410", "IMX410"),
        ("qhy461", "IMX461"),
        ("qhy533", "IMX533"),
        ("qhy585", "IMX585"),
        // QHY names the miniCam8 body QHYminiCam8M (GetQHYCCDModel), not QHY585, so the qhy585 key
        // never matched it. One key covers the mono body and any colour one.
        ("qhyminicam8", "IMX585"),
        ("qhy600", "IMX455"),
        // SVBONY (the SVBCameraSDK line; its SDK reports no sensor)
        ("sv605", "IMX533"), // SV605CC and SV605MC share the die
        ("sv705", "IMX585"),
    });

    internal static (string Key, string Die)[] Sort((string Key, string Die)[] entries)
    {
        var sorted = ((string Key, string Die)[])entries.Clone();
        Array.Sort(sorted, static (x, y) =>
        {
            var byLength = y.Key.Length.CompareTo(x.Key.Length);
            return byLength != 0 ? byLength : string.CompareOrdinal(x.Key, y.Key);
        });
        return sorted;
    }

    /// <summary>
    /// Looks up the sensor die name for a camera product name. The longest key the normalised name
    /// contains wins. Returns false (and a null <paramref name="sensorModel"/>) if the product name
    /// is unrecognised.
    /// </summary>
    public static bool TryGetSensorModel(string productName, [NotNullWhen(true)] out string? sensorModel)
        => TryGetSensorModel(productName, Entries, out sensorModel);

    /// <summary>The matcher over a given list, which must already be sorted by <see cref="Sort"/>.</summary>
    internal static bool TryGetSensorModel(string productName, (string Key, string Die)[] sortedEntries, [NotNullWhen(true)] out string? sensorModel)
    {
        sensorModel = null;
        if (string.IsNullOrWhiteSpace(productName)) return false;

        var normalised = Normalise(productName);

        foreach (var (key, die) in sortedEntries)
        {
            if (normalised.Contains(key, StringComparison.Ordinal))
            {
                sensorModel = die;
                return true;
            }
        }

        return false;
    }

    internal static string Normalise(string s)
    {
        Span<char> buffer = stackalloc char[s.Length];
        var w = 0;
        foreach (var c in s)
        {
            if (char.IsAsciiLetterOrDigit(c))
                buffer[w++] = char.ToLowerInvariant(c);
        }
        return new string(buffer[..w]);
    }
}
