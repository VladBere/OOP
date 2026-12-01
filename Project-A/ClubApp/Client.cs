namespace ClubApp;

// Клієнт (відвідувач) комп'ютерного клубу.
// Реалізує інтерфейс IDiscountable (реалізація).
// Має ігровий рахунок ClientAccount, створений у конструкторі (композиція).
public class Client : IDiscountable
{
    public const int MinAge = 14;                 // правило клубу: відвідувачі від 14 років
    public const double SilverHours = 20;         // години для рівня Silver
    public const double GoldHours = 100;          // години для рівня Gold

    private string nickname;
    private string fullName;
    private DateTime birthDate;
    private string phone;
    private double totalHoursPlayed;
    private readonly ClientAccount account;      // композиція

    // nickname — 3..16 символів: латинські літери, цифри, '_' (ArgumentException);
    // fullName — непорожній (ArgumentException);
    // birthDate — вік не менше 14 років (ArgumentOutOfRangeException);
    // phone — формат +380XXXXXXXXX (ArgumentException)
    public Client(string nickname, string fullName, DateTime birthDate, string phone)
    {
        throw new NotImplementedException();
    }

    public string Nickname
    {
        get => throw new NotImplementedException();
        private set => throw new NotImplementedException();
    }

    public string FullName
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public DateTime BirthDate
    {
        get => throw new NotImplementedException();
        private set => throw new NotImplementedException();
    }

    public string Phone
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    // Повних років
    public int Age
    {
        get => throw new NotImplementedException();
    }

    public double TotalHoursPlayed
    {
        get => throw new NotImplementedException();
    }

    // Обчислюється за TotalHoursPlayed: < 20 — Bronze, 20..99 — Silver, 100+ — Gold
    public LoyaltyLevel Loyalty
    {
        get => throw new NotImplementedException();
    }

    // Рахунок доступний через інтерфейс IAccount
    public IAccount Account
    {
        get => throw new NotImplementedException();
    }

    // Додати зіграні години (hours > 0, інакше ArgumentOutOfRangeException)
    public void AddPlayedHours(double hours)
    {
        throw new NotImplementedException();
    }

    // IDiscountable: Bronze — 0 %, Silver — 5 %, Gold — 10 %
    public int GetDiscountPercent()
    {
        throw new NotImplementedException();
    }

    // Формат: "gamer_01 (Ivan Petrenko), Silver, balance 150.00 UAH"
    public override string ToString()
    {
        throw new NotImplementedException();
    }
}
