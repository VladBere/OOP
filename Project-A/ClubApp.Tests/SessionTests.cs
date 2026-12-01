using ClubApp;

namespace ClubApp.Tests;

[TestClass]
public class SessionTests
{
    private Client client;
    private Workstation workstation;
    private DateTime start;

    [TestInitialize]
    public void Setup()
    {
        client = new Client("gamer_01", "Ivan Petrenko", DateTime.Today.AddYears(-20), "+380501234567");
        client.Account.PayInFunds(1000m);
        workstation = new Workstation(5, ZoneType.Vip, 120m, "i7-13700", "RTX 4070", 32, 240);
        start = new DateTime(2026, 12, 1, 18, 0, 0);
    }

    [TestCleanup]
    public void Cleanup()
    {
        client = null;
        workstation = null;
    }

    private Session CreateBookedSession(int hours)
    {
        workstation.Book();
        return new Session(client, workstation, start, hours);
    }

    // ===================== Конструктор і асоціації =====================

    [TestMethod]
    public void Constructor_ValidValues_SetsPropertiesAndIsActive()
    {
        // Act
        Session session = new Session(client, workstation, start, 3);

        // Assert
        Assert.AreSame(client, session.Client);
        Assert.AreSame(workstation, session.Workstation);
        Assert.AreEqual(start, session.StartTime);
        Assert.AreEqual(3, session.Hours);
        Assert.AreEqual(start.AddHours(3), session.EndTime);
        Assert.AreEqual(SessionStatus.Active, session.Status);
    }

    [TestMethod]
    public void Constructor_BronzeClient_CostWithoutDiscount()
    {
        // Act
        Session session = new Session(client, workstation, start, 3);

        // Assert
        Assert.AreEqual(360m, session.Cost);
    }

    [TestMethod]
    public void Constructor_SilverClient_CostWithFivePercentDiscount()
    {
        // Arrange
        client.AddPlayedHours(25);

        // Act
        Session session = new Session(client, workstation, start, 3);

        // Assert
        Assert.AreEqual(342m, session.Cost);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Constructor_NullClient_ThrowsArgumentNullException()
    {
        // Act
        _ = new Session(null, workstation, start, 2);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Constructor_NullWorkstation_ThrowsArgumentNullException()
    {
        // Act
        _ = new Session(client, null, start, 2);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(13)]
    public void Constructor_InvalidHours_ThrowsArgumentOutOfRangeException(int hours)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Session(client, workstation, start, hours));
    }

    [TestMethod]
    [DataRow(1, 108.0)]
    [DataRow(2, 216.0)]
    public void CalculateCost_GoldClient_TenPercentDiscount(int hours, double expected)
    {
        // Arrange
        client.AddPlayedHours(150);
        Session session = new Session(client, workstation, start, 1);

        // Act
        decimal cost = session.CalculateCost(hours);

        // Assert
        Assert.AreEqual((decimal)expected, cost);
    }

    // ===================== Finish / Cancel =====================

    [TestMethod]
    public void Finish_ActiveSession_FinishesReleasesWorkstationAndAddsHours()
    {
        // Arrange
        Session session = CreateBookedSession(3);

        // Act
        session.Finish();

        // Assert
        Assert.AreEqual(SessionStatus.Finished, session.Status);
        Assert.IsTrue(workstation.IsAvailable);
        Assert.AreEqual(3.0, client.TotalHoursPlayed, 1e-9);
    }

    [TestMethod]
    public void Finish_FinishedSession_ThrowsInvalidOperationException()
    {
        // Arrange
        Session session = CreateBookedSession(1);
        session.Finish();

        // Act + Assert
        Assert.ThrowsException<InvalidOperationException>(() => session.Finish());
    }

    [TestMethod]
    public void Cancel_ActiveSession_CancelsReleasesWorkstationAndRefunds()
    {
        // Arrange
        Session session = CreateBookedSession(2);
        decimal balanceBefore = client.Account.Balance;

        // Act
        session.Cancel();

        // Assert
        Assert.AreEqual(SessionStatus.Cancelled, session.Status);
        Assert.IsTrue(workstation.IsAvailable);
        Assert.AreEqual(balanceBefore + session.Cost, client.Account.Balance);
        Assert.AreEqual(0.0, client.TotalHoursPlayed);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Cancel_FinishedSession_ThrowsInvalidOperationException()
    {
        // Arrange
        Session session = CreateBookedSession(1);
        session.Finish();

        // Act
        session.Cancel();
    }

    // ===================== Extend =====================

    [TestMethod]
    public void Extend_EnoughMoney_AddsHoursAndChargesClient()
    {
        // Arrange
        Session session = CreateBookedSession(3);

        // Act
        bool result = session.Extend(2);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(5, session.Hours);
        Assert.AreEqual(600m, session.Cost);
        Assert.AreEqual(760m, client.Account.Balance);
        Assert.AreEqual(start.AddHours(5), session.EndTime);
    }

    [TestMethod]
    public void Extend_NotEnoughMoney_ReturnsFalseAndKeepsSession()
    {
        // Arrange
        Session session = CreateBookedSession(3);
        client.Account.WithdrawFunds(900m);          // залишок 100 грн

        // Act
        bool result = session.Extend(1);              // потрібно 120 грн

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(3, session.Hours);
        Assert.AreEqual(100m, client.Account.Balance);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(10)]
    public void Extend_InvalidExtraHours_ThrowsArgumentOutOfRangeException(int extra)
    {
        // Arrange (3 + 10 > 12)
        Session session = CreateBookedSession(3);

        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => session.Extend(extra));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Extend_CancelledSession_ThrowsInvalidOperationException()
    {
        // Arrange
        Session session = CreateBookedSession(2);
        session.Cancel();

        // Act
        session.Extend(1);
    }
}
