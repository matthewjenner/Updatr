using Updatr.Core.Sources;

namespace Updatr.Core.Tests.Sources;

/// <summary>"Stay on 10.x while 11 is out" - the major-line rules behind "within current major".</summary>
public sealed class VersionLineTests
{
    [Theory]
    [InlineData("10.0.7", 10L)]
    [InlineData("v2.1.0", 2L)]
    [InlineData("11", 11L)]
    [InlineData("8-beta.1", 8L)]
    [InlineData("2026.10.1", 2026L)]
    [InlineData("latest", null)]
    [InlineData("", null)]
    [InlineData("Unknown", null)]
    public void MajorIsTheFirstNumericPart(string version, long? major)
    {
        VersionLine.Major(version).Should().Be(major);
    }

    [Fact]
    public void NewestInMajorIgnoresOtherMajorsPreReleasesAndOlderVersions()
    {
        string[] versions = ["9.0.9", "10.0.0", "10.0.1", "10.0.7", "10.0.10", "10.1.0-rc.1", "11.0.0", "11.0.1"];

        VersionLine.NewestInMajor(versions, "10.0.1").Should().Be("10.0.10");
        VersionLine.NewestInMajor(versions, "10.0.10").Should().BeNull();
    }

    [Fact]
    public void InMajorUpdateOnlyWhenLatestIsANewMajor()
    {
        string[] versions = ["10.0.1", "10.0.7", "11.0.1"];

        // dotnet-ef on 10 with 11 out: the 10.x choice is offered.
        VersionLine.InMajorUpdate("10.0.1", "11.0.1", versions).Should().Be("10.0.7");

        // Latest is already in the line: no second choice.
        VersionLine.InMajorUpdate("10.0.1", "10.0.7", versions).Should().BeNull();

        // No update at all, or nothing newer in the line.
        VersionLine.InMajorUpdate("11.0.1", null, versions).Should().BeNull();
        VersionLine.InMajorUpdate("10.0.7", "11.0.1", versions).Should().BeNull();
    }

    [Fact]
    public void UpdateWithinMajorIsLatestWhenSameMajorElseTheInMajorChoice()
    {
        InstalledPackage same = new() { Source = "npm", Id = "a", Name = "a", InstalledVersion = "5.1.0", AvailableVersion = "5.4.2" };
        InstalledPackage newMajor = same with { InstalledVersion = "10.0.1", AvailableVersion = "11.0.1", AvailableInMajor = "10.0.7" };
        InstalledPackage onlyNewMajor = newMajor with { AvailableInMajor = null };
        InstalledPackage noMajor = same with { InstalledVersion = "Unknown", AvailableVersion = "2.0" };

        same.UpdateWithinMajor.Should().Be("5.4.2");
        newMajor.UpdateWithinMajor.Should().Be("10.0.7");
        onlyNewMajor.UpdateWithinMajor.Should().BeNull();
        noMajor.UpdateWithinMajor.Should().BeNull();
    }
}
