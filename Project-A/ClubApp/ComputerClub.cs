namespace ClubApp;

// Комп'ютерний клуб — клас, що відповідає предметній області в цілому.
// Робочі місця і клієнти передаються ззовні та можуть існувати окремо від клубу (агрегація).
// Сеанси створюються самим клубом і без нього не існують (композиція).
public class ComputerClub
{
    private string name;
    private string address;
    private readonly List<Workstation> workstations;   // агрегація
    private readonly List<Client> clients;             // агрегація
    private readonly List<Session> sessions;           // композиція

    // name, address — непорожні рядки (ArgumentException); колекції створюються порожніми
    public ComputerClub(string name, string address)
    {
        throw new NotImplementedException();
    }

    public string Name
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public string Address
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public IReadOnlyList<Workstation> Workstations
    {
        get => throw new NotImplementedException();
    }

    public IReadOnlyList<Client> Clients
    {
        get => throw new NotImplementedException();
    }

    public IReadOnlyList<Session> Sessions
    {
        get => throw new NotImplementedException();
    }

    // ---------- робочі місця (агрегація) ----------

    // null — ArgumentNullException; місце з таким номером уже є — ArgumentException
    public void AddWorkstation(Workstation workstation)
    {
        throw new NotImplementedException();
    }

    // false — місця з таким номером немає; зайняте місце — InvalidOperationException
    public bool RemoveWorkstation(int number)
    {
        throw new NotImplementedException();
    }

    // null — якщо не знайдено
    public Workstation FindWorkstation(int number)
    {
        throw new NotImplementedException();
    }

    // Вільні місця; zone == null — у всіх зонах
    public List<Workstation> GetAvailableWorkstations(ZoneType? zone = null)
    {
        throw new NotImplementedException();
    }

    // ---------- клієнти (агрегація) ----------

    // null — ArgumentNullException; клієнт з таким нікнеймом уже є — ArgumentException
    public void RegisterClient(Client client)
    {
        throw new NotImplementedException();
    }

    // Пошук за нікнеймом без урахування регістру; null — якщо не знайдено
    public Client FindClient(string nickname)
    {
        throw new NotImplementedException();
    }

    // ---------- сеанси (композиція) ----------

    // Створює сеанс: клієнт і робоче місце мають бути зареєстровані в клубі (ArgumentException),
    // місце має бути вільним (InvalidOperationException), вартість списується з рахунку клієнта
    // (недостатньо коштів — InvalidOperationException). Робоче місце бронюється, сеанс додається до списку.
    public Session StartSession(string nickname, int workstationNumber, int hours)
    {
        throw new NotImplementedException();
    }

    public List<Session> GetActiveSessions()
    {
        throw new NotImplementedException();
    }

    // Завершити всі активні сеанси (наприклад, при закритті клубу); повертає їх кількість
    public int FinishAllSessions()
    {
        throw new NotImplementedException();
    }

    // Виручка: сума вартості активних і завершених сеансів (скасовані не враховуються)
    public decimal CalculateRevenue()
    {
        throw new NotImplementedException();
    }

    // Відсоток зайнятих робочих місць (0, якщо місць немає)
    public double GetOccupancyPercent()
    {
        throw new NotImplementedException();
    }
}
