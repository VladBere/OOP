using System.Text.RegularExpressions;

namespace SportApp;

// Клас "Спортсмен" (Lab-3: конструктори, перевантаження)
public class Athlete
{
    // ---------- константи обмежень ----------
    public const int MinNameLength = 2;
    public const int MaxNameLength = 20;
    public const double MinWeight = 30.0;
    public const double MaxWeight = 200.0;
    public const int MaxMedals = 500;
    public const int MinAge = 10;
    public const int MaxEnergy = 100;
    public static readonly DateTime MinBirthDate = new DateTime(1950, 1, 1);

    // ---------- закриті поля (усі поля private) ----------
    private string name;
    private DateTime birthDate;
    private SportType sport;
    private double weight;
    private int medals;
    private bool isProfessional;

    // ---------- конструктори (NEW in Lab-3) ----------

    // 1) Конструктор без параметрів: значення за замовчуванням,
    //    реальні дані задаються ініціалізатором об'єкта: new Athlete { Name = ..., ... }
    public Athlete()
    {
        name = "No Name";
        birthDate = new DateTime(2000, 1, 1);
        sport = SportType.Football;
        weight = 70.0;
        medals = 0;
        isProfessional = false;
    }

    // 2) Ім'я + вид спорту (викликає інший конструктор цього класу)
    public Athlete(string name, SportType sport)
        : this(name, new DateTime(2000, 1, 1), sport)
    {
    }

    // 3) Ім'я + дата народження + вид спорту (викликає повний конструктор)
    public Athlete(string name, DateTime birthDate, SportType sport)
        : this(name, birthDate, sport, 70.0, 0, false)
    {
    }

    // 4) Повний конструктор: усі характеристики, перевірки — через властивості
    public Athlete(string name, DateTime birthDate, SportType sport, double weight, int medals, bool isProfessional)
    {
        Name = name;
        BirthDate = birthDate;
        Sport = sport;
        Weight = weight;
        Medals = medals;
        IsProfessional = isProfessional;
    }

    // ---------- властивості з перевірками в секції set ----------

    // Ім'я: 2..20 символів, лише латинські літери (слова через пробіл або дефіс)
    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(Name), "Error: name can't be null or empty!");
            value = value.Trim();
            if (value.Length < MinNameLength || value.Length > MaxNameLength)
                throw new ArgumentException($"Error: name length must be from {MinNameLength} to {MaxNameLength} characters!", nameof(Name));
            if (!IsLatinName(value))
                throw new ArgumentException("Error: name can contain only Latin letters (words separated by space or '-')!", nameof(Name));
            name = value;
        }
    }

    // Дата народження: не раніше 01.01.1950, вік не менше 10 років
    public DateTime BirthDate
    {
        get { return birthDate; }
        set
        {
            DateTime maxDate = DateTime.Today.AddYears(-MinAge);
            if (value.Date < MinBirthDate || value.Date > maxDate)
                throw new ArgumentOutOfRangeException(nameof(BirthDate),
                    $"Error: birth date must be from {MinBirthDate:dd.MM.yyyy} to {maxDate:dd.MM.yyyy} (age {MinAge}+)!");
            birthDate = value.Date;
        }
    }

    // Вид спорту: лише значення з переліку SportType
    public SportType Sport
    {
        get { return sport; }
        set
        {
            if (!Enum.IsDefined(typeof(SportType), value))
                throw new ArgumentException("Error: there is no such sport in the list!", nameof(Sport));
            sport = value;
        }
    }

    // Вага: 30..200 кг
    public double Weight
    {
        get { return weight; }
        set
        {
            if (double.IsNaN(value) || value < MinWeight || value > MaxWeight)
                throw new ArgumentOutOfRangeException(nameof(Weight), $"Error: weight must be from {MinWeight} to {MaxWeight} kg!");
            weight = Math.Round(value, 1);
        }
    }

    // Кількість медалей: 0..500
    public int Medals
    {
        get { return medals; }
        set
        {
            if (value < 0 || value > MaxMedals)
                throw new ArgumentOutOfRangeException(nameof(Medals), $"Error: number of medals must be from 0 to {MaxMedals}!");
            medals = value;
        }
    }

    public bool IsProfessional
    {
        get { return isProfessional; }
        set { isProfessional = value; }
    }

    // ---------- автовластивість зі значенням за замовчуванням ----------
    public string Country { get; set; } = "Ukraine";

    // ---------- властивості з різним рівнем доступу get / set ----------
    public int Energy { get; private set; } = MaxEnergy;
    public int TrainingHours { get; private set; } = 0;

    // ---------- обчислювальні властивості ----------
    public int Age
    {
        get
        {
            DateTime today = DateTime.Today;
            int age = today.Year - BirthDate.Year;
            if (BirthDate > today.AddYears(-age)) age--;
            return age;
        }
    }

    public int Rating
    {
        get { return Medals * 2 + TrainingHours + (IsProfessional ? 20 : 0) + Energy / 10; }
    }

    public string Category
    {
        get
        {
            if (Age < 18) return "Junior";
            if (Age < 35) return "Senior";
            return "Veteran";
        }
    }

    // ---------- загальнодоступні методи (поведінка) ----------

    // Тренування — перевантажені версії (NEW in Lab-3)

    // Train(): одна година звичайного тренування
    public bool Train()
    {
        return Train(1);
    }

    // Train(hours): кожна година витрачає 10 одиниць енергії
    public bool Train(int hours)
    {
        return Train(hours, 1);
    }

    // Train(hours, intensity): інтенсивність 1..3 множить і витрати енергії, і зараховані години
    public bool Train(int hours, int intensity)
    {
        CheckHours(hours, 1, 10);
        if (intensity < 1 || intensity > 3)
            throw new ArgumentOutOfRangeException(nameof(intensity), "Error: intensity must be from 1 to 3!");
        int cost = CalculateTrainingCost(hours) * intensity;
        if (Energy < cost) return false;
        ChangeEnergy(-cost);
        TrainingHours += hours * intensity;
        return true;
    }

    // Відпочинок — перевантажені версії (NEW in Lab-3)

    // Rest(): повноцінний сон 8 годин
    public void Rest()
    {
        Rest(8);
    }

    // Rest(hours): кожна година відновлює 15 одиниць енергії
    public void Rest(int hours)
    {
        CheckHours(hours, 1, 24);
        ChangeEnergy(hours * 15);
    }

    public bool CanCompete()
    {
        return Energy >= 30;
    }

    // Змагання: перемога, якщо рейтинг більший за рейтинг суперника (+1 медаль)
    public bool Compete(int opponentRating)
    {
        if (opponentRating < 0)
            throw new ArgumentOutOfRangeException(nameof(opponentRating), "Error: opponent rating can't be negative!");
        if (!CanCompete()) return false;
        int rating = Rating;
        ChangeEnergy(-30);
        if (rating > opponentRating)
        {
            if (Medals < MaxMedals) Medals++;
            return true;
        }
        return false;
    }

    // Змагання з іншим спортсменом (перевантажена версія, NEW in Lab-3)
    public bool Compete(Athlete opponent)
    {
        if (opponent == null)
            throw new ArgumentNullException(nameof(opponent), "Error: opponent can't be null!");
        if (ReferenceEquals(opponent, this))
            throw new ArgumentException("Error: athlete can't compete with himself!", nameof(opponent));
        return Compete(opponent.Rating);
    }

    // ---------- закриті методи ----------

    private bool IsLatinName(string value)
    {
        return Regex.IsMatch(value, @"^[A-Za-z]+([ \-][A-Za-z]+)*$");
    }

    private void CheckHours(int hours, int min, int max)
    {
        if (hours < min || hours > max)
            throw new ArgumentOutOfRangeException(nameof(hours), $"Error: hours must be from {min} to {max}!");
    }

    private int CalculateTrainingCost(int hours)
    {
        return hours * 10;
    }

    private void ChangeEnergy(int delta)
    {
        Energy = Math.Clamp(Energy + delta, 0, MaxEnergy);
    }
}
