namespace ClubApp;

// Ігровий рахунок клієнта. Реалізує інтерфейс IAccount (реалізація).
// Створюється всередині Client і не існує окремо від нього (композиція).
public class ClientAccount : IAccount
{
    private decimal balance;
    private int operationsCount;

    // Новий рахунок має нульовий баланс
    public ClientAccount()
    {
        throw new NotImplementedException();
    }

    public decimal Balance
    {
        get => throw new NotImplementedException();
    }

    // Кількість успішних операцій (поповнень і списань)
    public int OperationsCount
    {
        get => throw new NotImplementedException();
    }

    public void PayInFunds(decimal amount)
    {
        throw new NotImplementedException();
    }

    public bool WithdrawFunds(decimal amount)
    {
        throw new NotImplementedException();
    }
}
