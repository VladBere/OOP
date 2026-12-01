using ClubApp;

namespace ClubApp.Tests;

[TestClass]
public class ClientTests
{
    private Client client;
    private DateTime birthDate;

    [TestInitialize]
    public void Setup()
    {
        birthDate = DateTime.Today.AddYears(-20);
        client = new Client("gamer_01", "Ivan Petrenko", birthDate, "+380501234567");
    }

    [TestCleanup]
    public void Cleanup()
    {
        client = null;
    }

    // ===================== Конструктор і композиція =====================

    [TestMethod]
    public void Constructor_ValidValues_SetsProperties()
    {
        // Assert
        Assert.AreEqual("gamer_01", client.Nickname);
        Assert.AreEqual("Ivan Petrenko", client.FullName);
        Assert.AreEqual(birthDate, client.BirthDate);
        Assert.AreEqual("+380501234567", client.Phone);
        Assert.AreEqual(0.0, client.TotalHoursPlayed);
        Assert.AreEqual(LoyaltyLevel.Bronze, client.Loyalty);
    }

    [TestMethod]
    public void Constructor_CreatesEmptyAccount_Composition()
    {
        // Act
        IAccount account = client.Account;

        // Assert
        Assert.IsNotNull(account);
        Assert.IsInstanceOfType(account, typeof(ClientAccount));
        Assert.AreEqual(0m, account.Balance);
        Assert.AreSame(account, client.Account);
    }

    [TestMethod]
    [DataRow("ab")]
    [DataRow("this_nickname_is_long")]
    [DataRow("gamer 01")]
    [DataRow("геймер")]
    [DataRow("")]
    [DataRow(null)]
    public void Constructor_InvalidNickname_ThrowsArgumentException(string nickname)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentException>(
            () => new Client(nickname, "Ivan Petrenko", birthDate, "+380501234567"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Constructor_EmptyFullName_ThrowsArgumentException()
    {
        // Act
        _ = new Client("gamer_01", "  ", birthDate, "+380501234567");
    }

    [TestMethod]
    public void Constructor_YoungerThanMinAge_ThrowsArgumentOutOfRangeException()
    {
        // Arrange (до 14 років не вистачає одного дня)
        DateTime tooYoung = DateTime.Today.AddYears(-Client.MinAge).AddDays(1);

        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => new Client("young_gamer", "Petro Ivanenko", tooYoung, "+380501234567"));
    }

    [TestMethod]
    public void Constructor_ExactlyMinAge_IsAllowed()
    {
        // Arrange
        DateTime fourteen = DateTime.Today.AddYears(-Client.MinAge);

        // Act
        Client c = new Client("teen_gamer", "Petro Ivanenko", fourteen, "+380501234567");

        // Assert
        Assert.AreEqual(Client.MinAge, c.Age);
    }

    [TestMethod]
    [DataRow("0501234567")]
    [DataRow("+38050123456")]
    [DataRow("+3805012345678")]
    [DataRow("+380abcdefghi")]
    public void Constructor_InvalidPhone_ThrowsArgumentException(string phone)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentException>(
            () => new Client("gamer_02", "Ivan Petrenko", birthDate, phone));
    }

    [TestMethod]
    public void Age_BirthdayTomorrow_IsOneYearLess()
    {
        // Arrange
        Client c = new Client("gamer_03", "Olena Koval", DateTime.Today.AddYears(-25).AddDays(1), "+380671112233");

        // Act + Assert
        Assert.AreEqual(24, c.Age);
    }

    // ===================== Години, лояльність, знижка =====================

    [TestMethod]
    public void AddPlayedHours_SeveralTimes_SumsHours()
    {
        // Act
        client.AddPlayedHours(2.5);
        client.AddPlayedHours(3);

        // Assert
        Assert.AreEqual(5.5, client.TotalHoursPlayed, 1e-9);
    }

    [TestMethod]
    [DataRow(0.0)]
    [DataRow(-1.0)]
    public void AddPlayedHours_NonPositive_ThrowsArgumentOutOfRangeException(double hours)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => client.AddPlayedHours(hours));
    }

    [TestMethod]
    [DataRow(19.5, LoyaltyLevel.Bronze)]
    [DataRow(20.0, LoyaltyLevel.Silver)]
    [DataRow(99.9, LoyaltyLevel.Silver)]
    [DataRow(100.0, LoyaltyLevel.Gold)]
    public void Loyalty_DependsOnPlayedHours(double hours, LoyaltyLevel expected)
    {
        // Arrange
        client.AddPlayedHours(hours);

        // Act + Assert
        Assert.AreEqual(expected, client.Loyalty);
    }

    [TestMethod]
    [DataRow(5.0, 0)]
    [DataRow(25.0, 5)]
    [DataRow(150.0, 10)]
    public void GetDiscountPercent_DependsOnLoyalty(double hours, int expected)
    {
        // Arrange
        client.AddPlayedHours(hours);

        // Act
        int discount = client.GetDiscountPercent();

        // Assert
        Assert.AreEqual(expected, discount);
    }

    [TestMethod]
    public void IDiscountable_InterfaceVariable_WorksWithClient()
    {
        // Arrange
        client.AddPlayedHours(120);
        IDiscountable discountable = client;

        // Act + Assert
        Assert.AreEqual(10, discountable.GetDiscountPercent());
    }

    [TestMethod]
    public void ToString_ShowsNicknameNameLoyaltyAndBalance()
    {
        // Arrange
        client.Account.PayInFunds(150m);

        // Act
        string text = client.ToString();

        // Assert
        Assert.AreEqual("gamer_01 (Ivan Petrenko), Bronze, balance 150.00 UAH", text);
    }
}
