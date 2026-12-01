using ClubApp;

namespace ClubApp.Tests;

[TestClass]
public class HardwareConfigTests
{
    private HardwareConfig config;

    [TestInitialize]
    public void Setup()
    {
        config = new HardwareConfig("Ryzen 5 5600", "RTX 3060", 16, 144);
    }

    [TestCleanup]
    public void Cleanup()
    {
        config = null;
    }

    [TestMethod]
    public void Constructor_ValidValues_SetsAllProperties()
    {
        // Assert
        Assert.AreEqual("Ryzen 5 5600", config.Cpu);
        Assert.AreEqual("RTX 3060", config.Gpu);
        Assert.AreEqual(16, config.RamGb);
        Assert.AreEqual(144, config.MonitorHz);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_EmptyCpu_ThrowsArgumentException(string cpu)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentException>(() => new HardwareConfig(cpu, "RTX 3060", 16, 144));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Constructor_EmptyGpu_ThrowsArgumentException()
    {
        // Act
        _ = new HardwareConfig("Ryzen 5 5600", "", 16, 144);
    }

    [TestMethod]
    [DataRow(3)]
    [DataRow(257)]
    public void Constructor_RamOutOfRange_ThrowsArgumentOutOfRangeException(int ramGb)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HardwareConfig("Ryzen 5 5600", "RTX 3060", ramGb, 144));
    }

    [TestMethod]
    [DataRow(59)]
    [DataRow(501)]
    public void Constructor_MonitorHzOutOfRange_ThrowsArgumentOutOfRangeException(int hz)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new HardwareConfig("Ryzen 5 5600", "RTX 3060", 16, hz));
    }

    [TestMethod]
    [DataRow(16, 144, 46)]
    [DataRow(32, 240, 88)]
    [DataRow(64, 360, 164)]
    public void GetPerformanceScore_ReturnsRamTimesTwoPlusHzDivTen(int ramGb, int hz, int expected)
    {
        // Arrange
        HardwareConfig c = new HardwareConfig("i9-14900K", "RTX 4090", ramGb, hz);

        // Act
        int score = c.GetPerformanceScore();

        // Assert
        Assert.AreEqual(expected, score);
    }

    [TestMethod]
    public void UpgradeRam_BiggerValue_ChangesRamAndScore()
    {
        // Act
        config.UpgradeRam(32);

        // Assert
        Assert.AreEqual(32, config.RamGb);
        Assert.AreEqual(32 * 2 + 144 / 10, config.GetPerformanceScore());
    }

    [TestMethod]
    [DataRow(16)]
    [DataRow(8)]
    [DataRow(512)]
    public void UpgradeRam_NotBiggerOrTooBig_ThrowsArgumentOutOfRangeException(int newRam)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => config.UpgradeRam(newRam));
        Assert.AreEqual(16, config.RamGb);
    }

    [TestMethod]
    public void ToString_ReturnsReadableConfiguration()
    {
        // Act
        string text = config.ToString();

        // Assert
        Assert.AreEqual("Ryzen 5 5600 / RTX 3060 / 16 GB RAM / 144 Hz", text);
    }
}
