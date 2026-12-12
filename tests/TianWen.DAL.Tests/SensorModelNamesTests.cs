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
}
