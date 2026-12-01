using ClubApp;

namespace ClubApp.Tests;

[TestClass]
public class ClientAccountTests
{
    private ClientAccount account;

    [TestInitialize]
    public void Setup()
    {
        account = new ClientAccount();
    }

    [TestCleanup]
    public void Cleanup()
    {
        account = null;
    }

    [TestMethod]
    public void Constructor_NewAccount_HasZeroBalanceAndNoOperations()
    {
        // Assert
        Assert.AreEqual(0m, account.Balance);
        Assert.AreEqual(0, account.OperationsCount);
    }

    [TestMethod]
    public void PayInFunds_SeveralTimes_IncreasesBalanceAndCountsOperations()
    {
        // Act
        account.PayInFunds(100m);
        account.PayInFunds(50.5m);

        // Assert
        Assert.AreEqual(150.5m, account.Balance);
        Assert.AreEqual(2, account.OperationsCount);
    }

    [TestMethod]
    [DataRow(0.0)]
    [DataRow(-10.0)]
    public void PayInFunds_NonPositiveAmount_ThrowsArgumentOutOfRangeException(double amount)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => account.PayInFunds((decimal)amount));
        Assert.AreEqual(0m, account.Balance);
    }

    [TestMethod]
    public void WithdrawFunds_EnoughMoney_ReturnsTrueAndDecreasesBalance()
    {
        // Arrange
        account.PayInFunds(200m);

        // Act
        bool result = account.WithdrawFunds(120m);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(80m, account.Balance);
        Assert.AreEqual(2, account.OperationsCount);
    }

    [TestMethod]
    public void WithdrawFunds_WholeBalance_ReturnsTrueAndBalanceIsZero()
    {
        // Arrange
        account.PayInFunds(60m);

        // Act
        bool result = account.WithdrawFunds(60m);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(0m, account.Balance);
    }

    [TestMethod]
    public void WithdrawFunds_NotEnoughMoney_ReturnsFalseAndKeepsBalance()
    {
        // Arrange
        account.PayInFunds(50m);

        // Act
        bool result = account.WithdrawFunds(50.01m);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(50m, account.Balance);
        Assert.AreEqual(1, account.OperationsCount);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void WithdrawFunds_NonPositiveAmount_ThrowsArgumentOutOfRangeException()
    {
        // Act
        account.WithdrawFunds(-5m);
    }

    [TestMethod]
    public void IAccount_InterfaceVariable_WorksWithClientAccount()
    {
        // Arrange
        IAccount iAccount = account;

        // Act
        iAccount.PayInFunds(300m);
        bool result = iAccount.WithdrawFunds(100m);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(200m, iAccount.Balance);
    }
}
