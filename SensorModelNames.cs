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
        ("asi1600", "MN34230"), // ZWO ASI1600MM / MC (Pro / Cool), the Panasonic 4/3 16MP die
        // ZWO Seestar S50. Keyed as seestars50, not bare "seestar": ZWO also sells an S30 line, and a
        // bare key would give those a confidently wrong SENSOR card, which is worse than none.
        ("seestars50", "IMX462"),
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
        ("qhy163", "MN34230"), // QHY163M / C
        // SVBONY (the SVBCameraSDK line; its SDK reports no sensor)
        ("sv605", "IMX533"), // SV605CC and SV605MC share the die
        ("sv705", "IMX585"),
        // Player One, whose product names carry no number and so no die.
        // Artemis is qualified with the -C / -M suffix like Ares: Atik sold older Artemis-branded
        // cameras (Artemis HSC and others), and a bare key would fire on those. The IMX492 is
        // right for Player One only.
        ("artemisc", "IMX492"),
        ("artemism", "IMX492"),
        ("poseidon", "IMX571"),
        ("zeus", "IMX455"),
        // Qualified with the model suffix rather than left bare: "ares" is a substring of "Antares",
        // a brand and a star name, and a key that fires on the wrong product applies a confidently
        // wrong die.
        ("aresc", "IMX533"),
        ("aresm", "IMX533"),
        ("saturnc", "IMX533"),
        ("saturnm", "IMX533"),
        ("uranus", "IMX585"),
        ("xena", "IMX585"),
        ("ceresc", "IMX462"),
        // Deliberately NOT keyed: Player One Apollo is IMX428 or IMX432 by model, so one token cannot
        // answer. Sedna, Neptune, Mars and the Seestar S30 are not verified here.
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

        // "antares" is removed first: the Ares keys ("aresc", "aresm") are substrings of it, and a
        // letter after it (Antares Camera, Antares Mount) would otherwise fire them on another product.
        var normalised = Normalise(productName).Replace("antares", string.Empty, StringComparison.Ordinal);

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
