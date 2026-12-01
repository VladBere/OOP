using ClubApp;

namespace ClubApp.Tests;

[TestClass]
public class ComputerClubTests
{
    private ComputerClub club;
    private Workstation standard;
    private Workstation vip;
    private Workstation console;
    private Client client;

    [TestInitialize]
    public void Setup()
    {
        club = new ComputerClub("CyberZone", "Kharkiv, Nauky Ave 14");
        standard = new Workstation(1, ZoneType.Standard, 60m, "i5-12400F", "RTX 3060", 16, 144);
        vip = new Workstation(2, ZoneType.Vip, 120m, "i7-13700", "RTX 4070", 32, 240);
        console = new Workstation(3, ZoneType.Console, 80m, "PS5 APU", "PS5 GPU", 16, 120);
        client = new Client("gamer_01", "Ivan Petrenko", DateTime.Today.AddYears(-20), "+380501234567");
        client.Account.PayInFunds(500m);
    }

    [TestCleanup]
    public void Cleanup()
    {
        club = null;
        standard = vip = console = null;
        client = null;
    }

    private void FillClub()
    {
        club.AddWorkstation(standard);
        club.AddWorkstation(vip);
        club.AddWorkstation(console);
        club.RegisterClient(client);
    }

    // ===================== Конструктор =====================

    [TestMethod]
    public void Constructor_ValidValues_SetsNameAddressAndEmptyCollections()
    {
        // Assert
        Assert.AreEqual("CyberZone", club.Name);
        Assert.AreEqual("Kharkiv, Nauky Ave 14", club.Address);
        Assert.AreEqual(0, club.Workstations.Count);
        Assert.AreEqual(0, club.Clients.Count);
        Assert.AreEqual(0, club.Sessions.Count);
    }

    [TestMethod]
    [DataRow("", "Kharkiv")]
    [DataRow("CyberZone", " ")]
    [DataRow(null, "Kharkiv")]
    public void Constructor_EmptyNameOrAddress_ThrowsArgumentException(string name, string address)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentException>(() => new ComputerClub(name, address));
    }

    // ===================== Робочі місця (агрегація) =====================

    [TestMethod]
    public void AddWorkstation_NewNumber_AddsTheSameObject()
    {
        // Act
        club.AddWorkstation(vip);

        // Assert
        Assert.AreEqual(1, club.Workstations.Count);
        Assert.AreSame(vip, club.Workstations[0]);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AddWorkstation_Null_ThrowsArgumentNullException()
    {
        // Act
        club.AddWorkstation(null);
    }

    [TestMethod]
    public void AddWorkstation_DuplicateNumber_ThrowsArgumentException()
    {
        // Arrange
        club.AddWorkstation(vip);
        Workstation sameNumber = new Workstation(2, ZoneType.Standard, 60m, "i5-12400F", "RTX 3050", 16, 144);

        // Act + Assert
        Assert.ThrowsException<ArgumentException>(() => club.AddWorkstation(sameNumber));
        Assert.AreEqual(1, club.Workstations.Count);
    }

    [TestMethod]
    public void RemoveWorkstation_Existing_RemovesButObjectStillExists()
    {
        // Arrange
        FillClub();

        // Act
        bool removed = club.RemoveWorkstation(2);

        // Assert (агрегація: робоче місце існує й після видалення з клубу)
        Assert.IsTrue(removed);
        Assert.AreEqual(2, club.Workstations.Count);
        Assert.IsNull(club.FindWorkstation(2));
        Assert.AreEqual(120m, vip.CalculatePrice(1));
    }

    [TestMethod]
    public void RemoveWorkstation_Missing_ReturnsFalse()
    {
        // Arrange
        FillClub();

        // Act + Assert
        Assert.IsFalse(club.RemoveWorkstation(42));
        Assert.AreEqual(3, club.Workstations.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void RemoveWorkstation_Occupied_ThrowsInvalidOperationException()
    {
        // Arrange
        FillClub();
        club.StartSession("gamer_01", 1, 1);

        // Act
        club.RemoveWorkstation(1);
    }

    [TestMethod]
    public void FindWorkstation_ExistingAndMissing()
    {
        // Arrange
        FillClub();

        // Act + Assert
        Assert.AreSame(console, club.FindWorkstation(3));
        Assert.IsNull(club.FindWorkstation(99));
    }

    [TestMethod]
    public void GetAvailableWorkstations_AllZonesAndOneZone()
    {
        // Arrange
        FillClub();
        vip.Book();

        // Act
        List<Workstation> all = club.GetAvailableWorkstations();
        List<Workstation> consoles = club.GetAvailableWorkstations(ZoneType.Console);
        List<Workstation> vips = club.GetAvailableWorkstations(ZoneType.Vip);

        // Assert
        CollectionAssert.AreEquivalent(new List<Workstation> { standard, console }, all);
        CollectionAssert.AreEqual(new List<Workstation> { console }, consoles);
        Assert.AreEqual(0, vips.Count);
    }

    // ===================== Клієнти (агрегація) =====================

    [TestMethod]
    public void RegisterClient_NewNickname_AddsClient()
    {
        // Act
        club.RegisterClient(client);

        // Assert
        Assert.AreEqual(1, club.Clients.Count);
        Assert.AreSame(client, club.Clients[0]);
    }

    [TestMethod]
    public void RegisterClient_DuplicateNicknameIgnoringCase_ThrowsArgumentException()
    {
        // Arrange
        club.RegisterClient(client);
        Client twin = new Client("GAMER_01", "Petro Ivanenko", DateTime.Today.AddYears(-30), "+380671112233");

        // Act + Assert
        Assert.ThrowsException<ArgumentException>(() => club.RegisterClient(twin));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void RegisterClient_Null_ThrowsArgumentNullException()
    {
        // Act
        club.RegisterClient(null);
    }

    [TestMethod]
    [DataRow("gamer_01", true)]
    [DataRow("Gamer_01", true)]
    [DataRow("nobody", false)]
    public void FindClient_ByNicknameIgnoringCase(string nickname, bool found)
    {
        // Arrange
        club.RegisterClient(client);

        // Act
        Client result = club.FindClient(nickname);

        // Assert
        Assert.AreEqual(found, result != null);
    }

    // ===================== Сеанси (композиція) =====================

    [TestMethod]
    public void StartSession_ValidData_CreatesActiveSessionAndChargesClient()
    {
        // Arrange
        FillClub();

        // Act
        Session session = club.StartSession("gamer_01", 2, 2);

        // Assert
        Assert.IsNotNull(session);
        Assert.AreEqual(SessionStatus.Active, session.Status);
        Assert.AreSame(client, session.Client);
        Assert.AreSame(vip, session.Workstation);
        Assert.IsFalse(vip.IsAvailable);
        Assert.AreEqual(260m, client.Account.Balance);
        Assert.AreEqual(1, club.Sessions.Count);
    }

    [TestMethod]
    [DataRow("unknown", 1)]
    [DataRow("gamer_01", 77)]
    public void StartSession_UnknownClientOrWorkstation_ThrowsArgumentException(string nickname, int number)
    {
        // Arrange
        FillClub();

        // Act + Assert
        Assert.ThrowsException<ArgumentException>(() => club.StartSession(nickname, number, 1));
    }

    [TestMethod]
    public void StartSession_OccupiedWorkstation_ThrowsInvalidOperationException()
    {
        // Arrange
        FillClub();
        club.StartSession("gamer_01", 1, 1);

        // Act + Assert
        Assert.ThrowsException<InvalidOperationException>(() => club.StartSession("gamer_01", 1, 1));
    }

    [TestMethod]
    public void StartSession_NotEnoughMoney_ThrowsAndChangesNothing()
    {
        // Arrange
        FillClub();

        // Act (VIP на 5 год = 600 грн, на рахунку 500 грн)
        Assert.ThrowsException<InvalidOperationException>(() => club.StartSession("gamer_01", 2, 5));

        // Assert
        Assert.IsTrue(vip.IsAvailable);
        Assert.AreEqual(500m, client.Account.Balance);
        Assert.AreEqual(0, club.Sessions.Count);
    }

    [TestMethod]
    public void GetActiveSessions_AfterFinishingOne_ReturnsOnlyActive()
    {
        // Arrange
        FillClub();
        Session first = club.StartSession("gamer_01", 1, 1);
        Session second = club.StartSession("gamer_01", 3, 1);
        first.Finish();

        // Act
        List<Session> active = club.GetActiveSessions();

        // Assert
        CollectionAssert.AreEqual(new List<Session> { second }, active);
    }

    [TestMethod]
    public void FinishAllSessions_FinishesActiveAndReleasesWorkstations()
    {
        // Arrange
        FillClub();
        club.StartSession("gamer_01", 1, 1);
        club.StartSession("gamer_01", 3, 2);

        // Act
        int finished = club.FinishAllSessions();

        // Assert
        Assert.AreEqual(2, finished);
        Assert.AreEqual(0, club.GetActiveSessions().Count);
        Assert.AreEqual(3, club.GetAvailableWorkstations().Count);
        Assert.AreEqual(3.0, client.TotalHoursPlayed, 1e-9);
    }

    [TestMethod]
    public void CalculateRevenue_IgnoresCancelledSessions()
    {
        // Arrange
        FillClub();
        club.StartSession("gamer_01", 2, 2);                       // 240
        club.StartSession("gamer_01", 1, 1).Finish();              // 60
        club.StartSession("gamer_01", 3, 1).Cancel();              // 80 — повернуто

        // Act
        decimal revenue = club.CalculateRevenue();

        // Assert
        Assert.AreEqual(300m, revenue);
    }

    [TestMethod]
    public void GetOccupancyPercent_OneOfThreeOccupied_ReturnsThirtyThreePercent()
    {
        // Arrange
        FillClub();
        club.StartSession("gamer_01", 1, 1);

        // Act
        double percent = club.GetOccupancyPercent();

        // Assert
        Assert.AreEqual(100.0 / 3, percent, 0.01);
    }

    [TestMethod]
    public void GetOccupancyPercent_NoWorkstations_ReturnsZero()
    {
        // Act + Assert
        Assert.AreEqual(0.0, club.GetOccupancyPercent());
    }
}
