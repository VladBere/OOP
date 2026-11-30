using System.Globalization;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace SportApp;

// Клас "Спортсмен" (Lab-7: серіалізація / десеріалізація)
// OptIn: у JSON потрапляють лише властивості, позначені [JsonProperty] (головні характеристики)
[JsonObject(MemberSerialization.OptIn)]
public class Athlete
{
    // ---------- константи обмежень ----------
    public const int MinNameLength = 2;
    public const int MaxNameLength = 20;
    public const double MinWeight = 30.0;
    public const double MaxWeight = 200.0;
    public const int MaxMedals = 500;
    public const int MaxEnergy = 100;
    public const char Separator = ';';                       // роздільник для ToString / Parse
    public static readonly DateTime MinBirthDate = new DateTime(1950, 1, 1);

    // ---------- статичні закриті поля ----------
    private static int counter;      // кількість коректно створених об'єктів
    private static int minAge;       // мінімальний вік для реєстрації в клубі

    // ---------- статичні властивості ----------
    public static int Counter
    {
        get { return counter; }
    }

    // Обнулення лічильника при очищенні колекції (NEW in Lab-7)
    public static void ResetCounter()
    {
        counter = 0;
    }

    public static int MinAge
    {
        get { return minAge; }
        set
        {
            if (value < 5 || value > 18)
                throw new ArgumentOutOfRangeException(nameof(MinAge), "Error: minimal age must be from 5 to 18!");
            minAge = value;
        }
    }

    // ---------- статичний конструктор ----------
    static Athlete()
    {
        counter = 0;
        MinAge = 10;
    }

    // ---------- закриті поля ----------
    private string name;
    private DateTime birthDate;
    private SportType sport;
    private double weight;
    private int medals;
    private bool isProfessional;

    // ---------- конструктори ----------

    // 1) Конструктор без параметрів: значення за замовчуванням,
    //    реальні дані задаються ініціалізатором об'єкта: new Athlete { Name = ..., ... }
    public Athlete() : this(deserialization: false)
    {
        counter++;
    }

    // Конструктор для десеріалізації JSON (NEW in Lab-7): задає значення за замовчуванням і НЕ змінює лічильник.
    // Лічильник збільшується в OnDeserialized — лише якщо всі властивості пройшли перевірки.
    [JsonConstructor]
    private Athlete(bool deserialization)
    {
        name = "No Name";
        birthDate = new DateTime(2000, 1, 1);
        sport = SportType.Football;
        weight = 70.0;
        medals = 0;
        isProfessional = false;
    }

    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
        counter++;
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

    // 4) Повний конструктор: усі характеристики, перевірки — через властивості.
    //    Лічильник збільшується лише після успішного присвоєння всіх значень.
    public Athlete(string name, DateTime birthDate, SportType sport, double weight, int medals, bool isProfessional)
    {
        Name = name;
        BirthDate = birthDate;
        Sport = sport;
        Weight = weight;
        Medals = medals;
        IsProfessional = isProfessional;
        counter++;
    }

    // ---------- властивості (перевірки винесено у статичні методи Validate...) ----------

    [JsonProperty("full_name")]
    public string Name
    {
        get { return name; }
        set
        {
            ValidateName(value);
            name = value.Trim();
        }
    }

    [JsonProperty("date_of_birth")]
    public DateTime BirthDate
    {
        get { return birthDate; }
        set
        {
            ValidateBirthDate(value);
            birthDate = value.Date;
        }
    }

    [JsonProperty("discipline")]
    [JsonConverter(typeof(StringEnumConverter))]
    public SportType Sport
    {
        get { return sport; }
        set
        {
            ValidateSport(value);
            sport = value;
        }
    }

    [JsonProperty("weight_kg")]
    public double Weight
    {
        get { return weight; }
        set
        {
            ValidateWeight(value);
            weight = Math.Round(value, 1);
        }
    }

    [JsonProperty("medals_count")]
    public int Medals
    {
        get { return medals; }
        set
        {
            ValidateMedals(value);
            medals = value;
        }
    }

    [JsonProperty("is_pro")]
    public bool IsProfessional
    {
        get { return isProfessional; }
        set { isProfessional = value; }
    }

    // автовластивість зі значенням за замовчуванням
    public string Country { get; set; } = "Ukraine";

    // властивості з різним рівнем доступу get / set
    public int Energy { get; private set; } = MaxEnergy;
    public int TrainingHours { get; private set; } = 0;

    // обчислювальні властивості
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

    public bool Train()
    {
        return Train(1);
    }

    public bool Train(int hours)
    {
        return Train(hours, 1);
    }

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

    public void Rest()
    {
        Rest(8);
    }

    public void Rest(int hours)
    {
        CheckHours(hours, 1, 24);
        ChangeEnergy(hours * 15);
    }

    public bool CanCompete()
    {
        return Energy >= 30;
    }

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

    public bool Compete(Athlete opponent)
    {
        if (opponent == null)
            throw new ArgumentNullException(nameof(opponent), "Error: opponent can't be null!");
        if (ReferenceEquals(opponent, this))
            throw new ArgumentException("Error: athlete can't compete with himself!", nameof(opponent));
        return Compete(opponent.Rating);
    }

    // ---------- ToString ----------
    // Формат: Name;dd.MM.yyyy;Sport;Weight;Medals;IsProfessional;Country
    public override string ToString()
    {
        return string.Join(Separator,
            Name,
            BirthDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
            Sport,
            Weight.ToString(CultureInfo.InvariantCulture),
            Medals,
            IsProfessional,
            Country);
    }

    // ---------- статичні методи ----------

    // Перетворення рядка у формат ToString() на об'єкт Athlete
    public static Athlete Parse(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
            throw new ArgumentNullException(nameof(s), "Error: string can't be null or empty!");

        string[] parts = s.Split(Separator);
        if (parts.Length != 7)
            throw new FormatException($"Error: string must contain 7 values separated by '{Separator}', but contains {parts.Length}!");
        for (int i = 0; i < parts.Length; i++) parts[i] = parts[i].Trim();

        if (!DateTime.TryParseExact(parts[1], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate))
            throw new FormatException($"Error: '{parts[1]}' is not a date in format dd.MM.yyyy!");
        if (!Enum.TryParse(parts[2], true, out SportType sport) || !Enum.IsDefined(sport) || int.TryParse(parts[2], out _))
            throw new FormatException($"Error: '{parts[2]}' is not a known sport!");
        if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double weight))
            throw new FormatException($"Error: '{parts[3]}' is not a number (weight)!");
        if (!int.TryParse(parts[4], out int medals))
            throw new FormatException($"Error: '{parts[4]}' is not an integer (medals)!");
        if (!bool.TryParse(parts[5], out bool isPro))
            throw new FormatException($"Error: '{parts[5]}' is not a boolean value (True/False)!");
        if (parts[6].Length == 0)
            throw new FormatException("Error: country can't be empty!");

        // перевірки діапазонів виконуються властивостями в конструкторі (ArgumentException)
        return new Athlete(parts[0], birthDate, sport, weight, medals, isPro) { Country = parts[6] };
    }

    // Безпечне перетворення: повертає false замість exception
    public static bool TryParse(string s, out Athlete obj)
    {
        obj = null;
        try
        {
            obj = Parse(s);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    // Чи є спортсмен кандидатом до олімпійської збірної:
    // професіонал, вік 16..40 років, не менше 10 медалей
    public static bool IsOlympicCandidate(Athlete athlete)
    {
        if (athlete == null)
            throw new ArgumentNullException(nameof(athlete), "Error: athlete can't be null!");
        return athlete.IsProfessional && athlete.Age >= 16 && athlete.Age <= 40 && athlete.Medals >= 10;
    }

    // Повертає сильнішого з двох спортсменів (за рейтингом; при рівності — першого)
    public static Athlete GetStronger(Athlete first, Athlete second)
    {
        if (first == null || second == null)
            throw new ArgumentNullException(first == null ? nameof(first) : nameof(second), "Error: athlete can't be null!");
        return second.Rating > first.Rating ? second : first;
    }

    // Статичні методи перевірки значень (використовуються властивостями та основною програмою)
    public static void ValidateName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullException(nameof(Name), "Error: name can't be null or empty!");
        value = value.Trim();
        if (value.Length < MinNameLength || value.Length > MaxNameLength)
            throw new ArgumentException($"Error: name length must be from {MinNameLength} to {MaxNameLength} characters!", nameof(Name));
        if (!Regex.IsMatch(value, @"^[A-Za-z]+([ \-][A-Za-z]+)*$"))
            throw new ArgumentException("Error: name can contain only Latin letters (words separated by space or '-')!", nameof(Name));
    }

    public static void ValidateBirthDate(DateTime value)
    {
        DateTime maxDate = DateTime.Today.AddYears(-MinAge);
        if (value.Date < MinBirthDate || value.Date > maxDate)
            throw new ArgumentOutOfRangeException(nameof(BirthDate),
                $"Error: birth date must be from {MinBirthDate:dd.MM.yyyy} to {maxDate:dd.MM.yyyy} (age {MinAge}+)!");
    }

    public static void ValidateSport(SportType value)
    {
        if (!Enum.IsDefined(typeof(SportType), value))
            throw new ArgumentException("Error: there is no such sport in the list!", nameof(Sport));
    }

    public static void ValidateWeight(double value)
    {
        if (double.IsNaN(value) || value < MinWeight || value > MaxWeight)
            throw new ArgumentOutOfRangeException(nameof(Weight), $"Error: weight must be from {MinWeight} to {MaxWeight} kg!");
    }

    public static void ValidateMedals(int value)
    {
        if (value < 0 || value > MaxMedals)
            throw new ArgumentOutOfRangeException(nameof(Medals), $"Error: number of medals must be from 0 to {MaxMedals}!");
    }

    // ---------- закриті методи ----------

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
