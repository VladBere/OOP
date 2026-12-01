namespace ClubApp;

// Ігровий сеанс: клієнт грає за робочим місцем певну кількість годин.
// Знає про клієнта і робоче місце (асоціації).
// Створюється лише комп'ютерним клубом у методі ComputerClub.StartSession (композиція з ComputerClub).
public class Session
{
    public const int MaxHours = 12;

    private readonly Client client;             // асоціація
    private readonly Workstation workstation;   // асоціація
    private DateTime startTime;
    private int hours;
    private decimal cost;
    private SessionStatus status;

    // client, workstation — не null (ArgumentNullException); hours — 1..12 (ArgumentOutOfRangeException).
    // Вартість = workstation.HourlyRate * hours з урахуванням знижки клієнта (client.GetDiscountPercent()).
    // Новий сеанс має статус Active.
    internal Session(Client client, Workstation workstation, DateTime startTime, int hours)
    {
        throw new NotImplementedException();
    }

    public Client Client
    {
        get => throw new NotImplementedException();
    }

    public Workstation Workstation
    {
        get => throw new NotImplementedException();
    }

    public DateTime StartTime
    {
        get => throw new NotImplementedException();
    }

    public int Hours
    {
        get => throw new NotImplementedException();
    }

    // Час завершення: StartTime + Hours
    public DateTime EndTime
    {
        get => throw new NotImplementedException();
    }

    public decimal Cost
    {
        get => throw new NotImplementedException();
    }

    public SessionStatus Status
    {
        get => throw new NotImplementedException();
    }

    // Обчислити вартість hours годин для клієнта сеансу (зі знижкою)
    public decimal CalculateCost(int hours)
    {
        throw new NotImplementedException();
    }

    // Продовжити активний сеанс на extraHours (сумарно не більше 12 год, ArgumentOutOfRangeException);
    // доплата списується з рахунку клієнта; якщо коштів недостатньо — повертає false і сеанс не змінюється;
    // неактивний сеанс — InvalidOperationException
    public bool Extend(int extraHours)
    {
        throw new NotImplementedException();
    }

    // Завершити активний сеанс: статус Finished, робоче місце звільняється, клієнту зараховуються години;
    // неактивний сеанс — InvalidOperationException
    public void Finish()
    {
        throw new NotImplementedException();
    }

    // Скасувати активний сеанс: статус Cancelled, робоче місце звільняється, вартість повертається на рахунок;
    // неактивний сеанс — InvalidOperationException
    public void Cancel()
    {
        throw new NotImplementedException();
    }
}
