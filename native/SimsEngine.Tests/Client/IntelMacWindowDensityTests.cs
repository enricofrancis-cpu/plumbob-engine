using System.Runtime.InteropServices;
using SimsSDL;
using ClientProgram = SimsSDL.Program;

namespace SimsEngine.Tests.Client;

public sealed class IntelMacWindowDensityTests
{
    [Theory]
    [InlineData(true, Architecture.X64, false)]
    [InlineData(true, Architecture.Arm64, true)]
    [InlineData(false, Architecture.X64, true)]
    public void PlatformDefaults(bool isMac, Architecture arch, bool expected)
    {
        Assert.Equal(expected, ClientProgram.PreferHighPixelDensity(isMac, arch, null, null));
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("true", true)]
    [InlineData("YES", true)]
    [InlineData("off", false)]
    [InlineData("0", false)]
    public void EnvironmentOverride(string option, bool expected)
    {
        Assert.Equal(expected, ClientProgram.PreferHighPixelDensity(true, Architecture.X64, null, option));
    }

    [Fact]
    public void CommandLineOverridesEnvironment()
    {
        Assert.True(ClientProgram.PreferHighPixelDensity(true, Architecture.X64, true, "0"));
        Assert.False(ClientProgram.PreferHighPixelDensity(false, Architecture.X64, false, "1"));
    }

    [Fact]
    public void CommandLineFlagsAreParsed()
    {
        Assert.True(new Options(["--retina"]).HighPixelDensity);
        Assert.False(new Options(["--no-retina"]).HighPixelDensity);
    }
}
