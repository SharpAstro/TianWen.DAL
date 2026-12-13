using System.Collections.Generic;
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
    public void LongerKeyWinsWhicheverOrderTheListWasWritten()
    {
        var a = SensorModelNames.Sort([("asi22", "SHORT"), ("asi220", "LONG")]);
        var b = SensorModelNames.Sort([("asi220", "LONG"), ("asi22", "SHORT")]);
        Assert.True(SensorModelNames.TryGetSensorModel("ASI220MM", a, out var x));
        Assert.True(SensorModelNames.TryGetSensorModel("ASI220MM", b, out var y));
        Assert.Equal("LONG", x);
        Assert.Equal("LONG", y);
    }
}
