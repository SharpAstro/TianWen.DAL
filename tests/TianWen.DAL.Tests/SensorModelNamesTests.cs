using System.Collections.Generic;
using System.Linq;
using TianWen.DAL;
using Xunit;

namespace TianWen.DAL.Tests;

public class SensorModelNamesTests
{
    [Theory]
    [InlineData("ZWO ASI585MC Pro", "IMX585")]
    [InlineData("QHY585C", "IMX585")]
    [InlineData("SV705C", "IMX585")]
    [InlineData("ZWO ASI533MC Pro", "IMX533")]
    [InlineData("QHYminiCam8M", "IMX585")]
    [InlineData("QHYminiCam8C", "IMX585")]
    public void KnownNamesMapToTheirSensor(string productName, string expected)
    {
        Assert.True(SensorModelNames.TryGetSensorModel(productName, out var sensor));
        Assert.Equal(expected, sensor);
    }

    [Fact]
    public void UnrecognisedNameReturnsFalse()
    {
        Assert.False(SensorModelNames.TryGetSensorModel("Acme NoSuchCam 9000", out var sensor));
        Assert.Null(sensor);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void NullEmptyAndWhitespaceReturnFalse(string? productName)
    {
        Assert.False(SensorModelNames.TryGetSensorModel(productName!, out var sensor));
        Assert.Null(sensor);
    }

    [Fact]
    public void EveryKeyResolvesToItsOwnDie()
    {
        foreach (var (key, die) in SensorModelNames.Entries)
        {
            Assert.True(SensorModelNames.TryGetSensorModel(key, out var sensor), key);
            Assert.Equal(die, sensor);
        }
    }

    [Fact]
    public void KeysAreUniqueNonEmptyAndNormalised()
    {
        var seen = new HashSet<string>();
        foreach (var (key, _) in SensorModelNames.Entries)
        {
            Assert.NotEmpty(key);
            Assert.Equal(key, SensorModelNames.Normalise(key));
            Assert.True(seen.Add(key), $"duplicate key {key}");
        }
    }

    [Theory]
    [InlineData("QHY600 ASI2600")]
    [InlineData("ASI2600 QHY600")]
    public void LongestKeyWinsWhateverItsPosition(string productName)
    {
        Assert.True(SensorModelNames.TryGetSensorModel(productName, out var sensor));
        Assert.Equal("IMX571", sensor);
    }

    [Fact]
    public void RealTableLongestKeyWinsForEveryPairInEitherOrder()
    {
        var entries = SensorModelNames.Entries;
        foreach (var a in entries)
        {
            foreach (var b in entries)
            {
                if (a.Key == b.Key || a.Die == b.Die) continue;
                var name = a.Key + b.Key;
                var expected = entries
                    .Where(e => name.Contains(e.Key, System.StringComparison.Ordinal))
                    .OrderByDescending(e => e.Key.Length).ThenBy(e => e.Key, System.StringComparer.Ordinal)
                    .First().Die;
                Assert.True(SensorModelNames.TryGetSensorModel(name, out var sensor), name);
                Assert.Equal(expected, sensor);
            }
        }
    }

    [Fact]
    [Trait("Category", "Invariant")]
    public void EntriesAreSortedByLengthDescendingThenOrdinalKey()
    {
        var e = SensorModelNames.Entries;
        for (var i = 1; i < e.Length; i++)
        {
            var (p, c) = (e[i - 1].Key, e[i].Key);
            Assert.True(p.Length > c.Length || (p.Length == c.Length && string.CompareOrdinal(p, c) < 0), $"{p} before {c}");
        }
    }

    [Fact]
    public void EqualLengthKeysTieBreakOrdinallyWhateverTheWrittenOrder()
    {
        var a = SensorModelNames.Sort([("bbb", "B"), ("aaa", "A")]);
        var b = SensorModelNames.Sort([("aaa", "A"), ("bbb", "B")]);
        Assert.Equal(a, b);
        Assert.Equal("aaa", a[0].Key);
        Assert.True(SensorModelNames.TryGetSensorModel("aaabbb", a, out var s));
        Assert.Equal("A", s);
    }

    [Fact]
    public void LongerKeyWinsWhicheverOrderTheListWasWritten()
    {
        var a = SensorModelNames.Sort([("asi22", "SHORT"), ("asi220", "LONG")]);
        var b = SensorModelNames.Sort([("asi220", "LONG"), ("asi22", "SHORT")]);
        Assert.True(SensorModelNames.TryGetSensorModel("ASI220MM", a, out var x));
        Assert.True(SensorModelNames.TryGetSensorModel("ASI220MM", b, out var y));
        Assert.Equal("LONG", x);
        Assert.Equal("LONG", y);
    }

    // One hand-written row per table entry, so a changed die fails a row.
    [Theory]
    [InlineData("ZWO ASI120MM Mini", "AR0130")]
    [InlineData("ZWO ASI174MM", "IMX174")]
    [InlineData("ZWO ASI178MC", "IMX178")]
    [InlineData("ZWO ASI183MM Pro", "IMX183")]
    [InlineData("ZWO ASI224MC", "IMX224")]
    [InlineData("ZWO ASI2600MC Pro", "IMX571")]
    [InlineData("ZWO ASI290MM", "IMX290")]
    [InlineData("ZWO ASI294MC Pro", "IMX492")]
    [InlineData("ZWO ASI385MC", "IMX385")]
    [InlineData("ZWO ASI432MM", "IMX432")]
    [InlineData("ZWO ASI462MC", "IMX462")]
    [InlineData("ZWO ASI482MC", "IMX482")]
    [InlineData("ZWO ASI533MC Pro", "IMX533")]
    [InlineData("ZWO ASI585MC", "IMX585")]
    [InlineData("ZWO ASI6200MM Pro", "IMX455")]
    [InlineData("ZWO ASI662MC", "IMX662")]
    [InlineData("ZWO ASI664MC", "IMX664")]
    [InlineData("ZWO ASI676MC", "IMX676")]
    [InlineData("ZWO ASI678MC", "IMX678")]
    [InlineData("ZWO ASI715MC", "IMX715")]
    [InlineData("ZWO ASI220MM Mini", "IMX662")]
    [InlineData("ZWO ASI2400MC Pro", "IMX410")]
    [InlineData("ZWO ASI1600MM Pro", "MN34230")]
    [InlineData("Seestar S50", "IMX462")]
    [InlineData("QHY183M", "IMX183")]
    [InlineData("QHY268M", "IMX571")]
    [InlineData("QHY294PROC", "IMX492")]
    [InlineData("QHY410C", "IMX410")]
    [InlineData("QHY461", "IMX461")]
    [InlineData("QHY533M", "IMX533")]
    [InlineData("QHY585C", "IMX585")]
    [InlineData("QHYminiCam8M", "IMX585")]
    [InlineData("QHY600M", "IMX455")]
    [InlineData("QHY163M", "MN34230")]
    [InlineData("SVBONY SV605CC", "IMX533")]
    [InlineData("SVBONY SV705C", "IMX585")]
    [InlineData("Player One Artemis-C", "IMX492")]
    [InlineData("Player One Artemis-M Pro", "IMX492")]
    [InlineData("Player One Poseidon-C Pro", "IMX571")]
    [InlineData("Player One Zeus-M", "IMX455")]
    [InlineData("Player One Ares-C Pro", "IMX533")]
    [InlineData("Player One Ares-M", "IMX533")]
    [InlineData("Player One Saturn-C", "IMX533")]
    [InlineData("Player One Saturn-M SQR", "IMX533")]
    [InlineData("Player One Uranus-C", "IMX585")]
    [InlineData("Player One Xena-M", "IMX585")]
    [InlineData("Player One Ceres-C", "IMX462")]
    public void EveryTableEntryResolvesARealisticProductName(string productName, string expected)
    {
        Assert.True(SensorModelNames.TryGetSensorModel(productName, out var sensor), productName);
        Assert.Equal(expected, sensor);
    }

    // Product cases of tianwen's FilterCurveDatabaseTests, curve names mapped to dies.
    [Theory]
    [InlineData("ZWO ASI294MM", "IMX492")]
    [InlineData("ZWO ASI2600MM DUO", "IMX571")]
    [InlineData("ZWO ASI183MM Pro", "IMX183")]
    [InlineData("ZWO ASI462MC", "IMX462")]
    [InlineData("SVBONY SV605MC", "IMX533")]
    [InlineData("SV605CC", "IMX533")]
    [InlineData("SV605MC Pro", "IMX533")]
    [InlineData("Svbony Sv 605 CC", "IMX533")]
    [InlineData("SVBony SV705C", "IMX585")]
    public void TianWenProductCasesResolveToTheirDie(string productName, string expected)
    {
        Assert.True(SensorModelNames.TryGetSensorModel(productName, out var sensor), productName);
        Assert.Equal(expected, sensor);
    }

    [Theory]
    [InlineData("Antares focal reducer")]
    [InlineData("Antares")]
    [InlineData("Antares Camera")]
    [InlineData("Antares Mount")]
    [InlineData("Antares M")]
    [InlineData("notAvailable")]
    [InlineData("Player One Apollo-M")]
    [InlineData("Seestar S30")]
    [InlineData("Atik Artemis HSC")]
    public void ANameThatOnlyLooksLikeACameraResolvesNothing(string productName)
    {
        Assert.False(SensorModelNames.TryGetSensorModel(productName, out var sensor), productName);
        Assert.Null(sensor);
    }
}
