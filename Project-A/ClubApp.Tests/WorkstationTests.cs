using ClubApp;

namespace ClubApp.Tests;

[TestClass]
public class WorkstationTests
{
    private Workstation workstation;

    [TestInitialize]
    public void Setup()
    {
        workstation = new Workstation(5, ZoneType.Vip, 120m, "i7-13700", "RTX 4070", 32, 240);
    }

    [TestCleanup]
    public void Cleanup()
    {
        workstation = null;
    }

    // ===================== Конструктор і композиція =====================

    [TestMethod]
    public void Constructor_ValidValues_SetsPropertiesAndIsAvailable()
    {
        // Assert
        Assert.AreEqual(5, workstation.Number);
        Assert.AreEqual(ZoneType.Vip, workstation.Zone);
        Assert.AreEqual(120m, workstation.HourlyRate);
        Assert.IsTrue(workstation.IsAvailable);
    }

    [TestMethod]
    public void Constructor_CreatesHardwareConfig_Composition()
    {
        // Act
        HardwareConfig hardware = workstation.Hardware;

        // Assert
        Assert.IsNotNull(hardware);
        Assert.AreEqual("i7-13700", hardware.Cpu);
        Assert.AreEqual("RTX 4070", hardware.Gpu);
        Assert.AreEqual(32, hardware.RamGb);
        Assert.AreEqual(240, hardware.MonitorHz);
        Assert.AreSame(hardware, workstation.Hardware);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(1000)]
    public void Constructor_InvalidNumber_ThrowsArgumentOutOfRangeException(int number)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => new Workstation(number, ZoneType.Standard, 60m, "i5-12400F", "RTX 3050", 16, 144));
    }

    [TestMethod]
    [DataRow(9.99)]
    [DataRow(1000.01)]
    public void Constructor_InvalidHourlyRate_ThrowsArgumentOutOfRangeException(double rate)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => new Workstation(1, ZoneType.Standard, (decimal)rate, "i5-12400F", "RTX 3050", 16, 144));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Constructor_InvalidHardware_ThrowsArgumentOutOfRangeException()
    {
        // Act (2 GB RAM — менше мінімуму HardwareConfig)
        _ = new Workstation(1, ZoneType.Standard, 60m, "i5-12400F", "RTX 3050", 2, 144);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void HourlyRate_SetInvalidValue_ThrowsArgumentOutOfRangeException()
    {
        // Act
        workstation.HourlyRate = 0m;
    }

    // ===================== IBookable =====================

    [TestMethod]
    public void Book_AvailableWorkstation_BecomesOccupied()
    {
        // Act
        workstation.Book();

        // Assert
        Assert.IsFalse(workstation.IsAvailable);
    }

    [TestMethod]
    public void Book_OccupiedWorkstation_ThrowsInvalidOperationException()
    {
        // Arrange
        workstation.Book();

        // Act + Assert
        Assert.ThrowsException<InvalidOperationException>(() => workstation.Book());
    }

    [TestMethod]
    public void Release_OccupiedWorkstation_BecomesAvailable()
    {
        // Arrange
        workstation.Book();

        // Act
        workstation.Release();

        // Assert
        Assert.IsTrue(workstation.IsAvailable);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Release_AvailableWorkstation_ThrowsInvalidOperationException()
    {
        // Act
        workstation.Release();
    }

    [TestMethod]
    public void IBookable_InterfaceVariable_WorksWithWorkstation()
    {
        // Arrange
        IBookable bookable = workstation;

        // Act
        bookable.Book();

        // Assert
        Assert.IsFalse(bookable.IsAvailable);
        Assert.IsFalse(workstation.IsAvailable);
    }

    // ===================== CalculatePrice / ToString =====================

    [TestMethod]
    [DataRow(1, 120.0)]
    [DataRow(3, 360.0)]
    [DataRow(12, 1440.0)]
    public void CalculatePrice_Hours_ReturnsRateTimesHours(int hours, double expected)
    {
        // Act
        decimal price = workstation.CalculatePrice(hours);

        // Assert
        Assert.AreEqual((decimal)expected, price);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-2)]
    public void CalculatePrice_NonPositiveHours_ThrowsArgumentOutOfRangeException(int hours)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => workstation.CalculatePrice(hours));
    }

    [TestMethod]
    public void ToString_ShowsNumberZoneRateAndState()
    {
        // Act
        string free = workstation.ToString();
        workstation.Book();
        string occupied = workstation.ToString();

        // Assert
        Assert.AreEqual("#5 Vip 120 UAH/h (free)", free);
        Assert.AreEqual("#5 Vip 120 UAH/h (occupied)", occupied);
    }
}
