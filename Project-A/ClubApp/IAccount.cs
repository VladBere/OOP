namespace ClubApp;

// Ігровий рахунок клієнта: поповнення та списання коштів
public interface IAccount
{
    // Поточний баланс, грн
    decimal Balance { get; }

    // Поповнити рахунок на amount грн (amount > 0, інакше ArgumentOutOfRangeException)
    void PayInFunds(decimal amount);

    // Списати amount грн; повертає false, якщо коштів недостатньо (amount > 0, інакше ArgumentOutOfRangeException)
    bool WithdrawFunds(decimal amount);
}
