namespace ClubApp;

// Робоче (ігрове) місце клубу.
// Реалізує інтерфейс IBookable (реалізація).
// Містить HardwareConfig, який створюється в конструкторі (композиція).
public class Workstation : IBookable
{
    public const int MaxNumber = 999;
    public const decimal MinHourlyRate = 10m;
    public const decimal MaxHourlyRate = 1000m;

    private int number;
    private ZoneType zone;
    private decimal hourlyRate;
    private bool isOccupied;
    private readonly HardwareConfig hardware;   // композиція

    // number — 1..999, hourlyRate — 10..1000 грн/год (ArgumentOutOfRangeException);
    // параметри cpu, gpu, ramGb, monitorHz використовуються для створення HardwareConfig усередині конструктора
    public Workstation(int number, ZoneType zone, decimal hourlyRate, string cpu, string gpu, int ramGb, int monitorHz)
    {
        throw new NotImplementedException();
    }

    public int Number
    {
        get => throw new NotImplementedException();
        private set => throw new NotImplementedException();
    }

    public ZoneType Zone
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    // Вартість години, грн
    public decimal HourlyRate
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public HardwareConfig Hardware
    {
        get => throw new NotImplementedException();
    }

    // IBookable
    public bool IsAvailable
    {
        get => throw new NotImplementedException();
    }

    public void Book()
    {
        throw new NotImplementedException();
    }

    public void Release()
    {
        throw new NotImplementedException();
    }

    // Вартість hours годин гри без знижки (hours > 0, інакше ArgumentOutOfRangeException)
    public decimal CalculatePrice(int hours)
    {
        throw new NotImplementedException();
    }

    // Формат: "#5 Vip 120 UAH/h (free)" або "#5 Vip 120 UAH/h (occupied)"
    public override string ToString()
    {
        throw new NotImplementedException();
    }
}
