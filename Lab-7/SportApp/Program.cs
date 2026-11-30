using System.Globalization;
using Newtonsoft.Json;

namespace SportApp;

// ================== Lab-7. Serialization / Deserialization ==================
// Колекція List<Athlete> зберігається у файли *.csv (поелементно, через ToString / TryParse)
// та *.json (уся колекція одразу, Newtonsoft.Json) і зчитується з них.

public static class Program
{
    private static readonly Random random = new Random();
    private static readonly List<Athlete> athletes = new List<Athlete>();
    private static int capacity;

    public static void Main()
    {
        Console.WriteLine("=== SPORT CLUB: athletes register (Lab-7) ===");
        capacity = ReadCapacity();

        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            string choice = Console.ReadLine()?.Trim();
            Console.WriteLine();
            switch (choice)
            {
                case "1": AddAthleteMenu(); break;
                case "2": ShowAll(); break;
                case "3": FindAthleteMenu(); break;
                case "4": DemonstrateBehavior(); break;
                case "5": DeleteAthleteMenu(); break;
                case "6": DemonstrateStatic(); break;
                case "7": SaveMenu(); break;
                case "8": LoadMenu(); break;
                case "9": ClearMenu(); break;
                case "0":
                    exit = true;
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Unknown menu item. Try again.");
                    break;
            }
        }
    }

    // ============ МЕТОДИ, НЕЗАЛЕЖНІ ВІД ВВЕДЕННЯ / ВИВЕДЕННЯ ============

    // Додає спортсмена до колекції, якщо не перевищено максимальну кількість.
    public static bool AddAthlete(List<Athlete> list, Athlete athlete, int maxCount)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        if (athlete == null) throw new ArgumentNullException(nameof(athlete));
        if (maxCount <= 0) throw new ArgumentOutOfRangeException(nameof(maxCount), "Error: max count must be positive!");
        if (list.Count >= maxCount) return false;
        list.Add(athlete);
        return true;
    }

    // Пошук за частиною імені (без урахування регістру) — List<T>.FindAll
    public static List<Athlete> FindByName(List<Athlete> list, string namePart)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        if (string.IsNullOrWhiteSpace(namePart)) return new List<Athlete>();
        string text = namePart.Trim();
        return list.FindAll(a => a.Name.Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    // Пошук за видом спорту — List<T>.FindAll
    public static List<Athlete> FindBySport(List<Athlete> list, SportType sport)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        return list.FindAll(a => a.Sport == sport);
    }

    // Пошук за порядковим номером у таблиці (1..Count)
    public static Athlete GetByNumber(List<Athlete> list, int number)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        if (number < 1 || number > list.Count) return null;
        return list[number - 1];
    }

    // Порядковий номер об'єкта в колекції (List<T>.IndexOf), 0 — не знайдено
    public static int GetNumber(List<Athlete> list, Athlete athlete)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        return list.IndexOf(athlete) + 1;
    }

    // Видалення за порядковим номером — List<T>.RemoveAt
    public static bool RemoveByNumber(List<Athlete> list, int number)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        if (number < 1 || number > list.Count) return false;
        list.RemoveAt(number - 1);
        return true;
    }

    // Видалення всіх спортсменів заданого виду спорту — List<T>.RemoveAll
    public static int RemoveBySport(List<Athlete> list, SportType sport)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        return list.RemoveAll(a => a.Sport == sport);
    }


    // ============ СЕРІАЛІЗАЦІЯ / ДЕСЕРІАЛІЗАЦІЯ (NEW in Lab-7) ============

    public const string CsvHeader = "Name;BirthDate;Sport;Weight;Medals;IsProfessional;Country";

    // Поелементна csv-серіалізація: заголовок + по одному рядку ToString() на об'єкт.
    // Повертає кількість збережених об'єктів.
    public static int SaveToCsv(List<Athlete> list, string path)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path), "Error: file name can't be empty!");
        List<string> lines = new List<string> { CsvHeader };
        foreach (Athlete item in list)
            lines.Add(item.ToString());
        File.WriteAllLines(path, lines);
        return list.Count;
    }

    // Поелементна csv-десеріалізація: заголовок пропускається,
    // до результату додаються лише рядки, що пройшли Athlete.TryParse (інші — пропускаються).
    public static List<Athlete> ReadFromCsv(string path, out int skipped)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path), "Error: file name can't be empty!");
        List<Athlete> result = new List<Athlete>();
        skipped = 0;
        string[] lines = File.ReadAllLines(path);
        for (int i = 0; i < lines.Length; i++)
        {
            if (i == 0 && lines[i].Trim() == CsvHeader) continue;     // заголовок
            if (string.IsNullOrWhiteSpace(lines[i])) continue;        // порожній рядок
            if (Athlete.TryParse(lines[i], out Athlete athlete))
                result.Add(athlete);
            else
                skipped++;
        }
        return result;
    }

    // json-серіалізація всієї колекції одразу
    public static int SaveToJson(List<Athlete> list, string path)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path), "Error: file name can't be empty!");
        string json = JsonConvert.SerializeObject(list, Formatting.Indented);
        File.WriteAllText(path, json);
        return list.Count;
    }

    // json-десеріалізація всієї колекції одразу
    public static List<Athlete> ReadFromJson(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path), "Error: file name can't be empty!");
        string json = File.ReadAllText(path);
        List<Athlete> result = JsonConvert.DeserializeObject<List<Athlete>>(json);
        return result ?? new List<Athlete>();
    }

    // Додає зчитані об'єкти до колекції (не більше maxCount). Повертає кількість доданих.
    public static int AddLoaded(List<Athlete> list, List<Athlete> loaded, int maxCount)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        if (loaded == null) throw new ArgumentNullException(nameof(loaded));
        int free = Math.Max(0, maxCount - list.Count);
        List<Athlete> toAdd = loaded.Take(free).ToList();
        list.AddRange(toAdd);
        return toAdd.Count;
    }

    // Очищення колекції та статичного лічильника. Повертає кількість видалених об'єктів.
    public static int ClearAll(List<Athlete> list)
    {
        if (list == null) throw new ArgumentNullException(nameof(list));
        int removed = list.Count;
        list.Clear();
        Athlete.ResetCounter();
        return removed;
    }

    // ======================= MENU =======================

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("---------------- MENU ----------------");
        Console.WriteLine("1 - Add athlete");
        Console.WriteLine("2 - Show all athletes");
        Console.WriteLine("3 - Find athlete");
        Console.WriteLine("4 - Demonstrate behavior");
        Console.WriteLine("5 - Delete athlete");
        Console.WriteLine("6 - Demonstrate static methods");
        Console.WriteLine("7 - Save collection to file");
        Console.WriteLine("8 - Load collection from file");
        Console.WriteLine("9 - Clear collection");
        Console.WriteLine("0 - Exit");
        Console.Write("Your choice ---> ");
    }

    private static int ReadCapacity()
    {
        while (true)
        {
            Console.Write("Enter max number of athletes N (1..100) ---> ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int n) && n > 0 && n <= 100)
                return n;
            Console.WriteLine("Error: N must be an integer from 1 to 100.");
        }
    }

    // Текст повідомлення exception без службового "(Parameter '...')"
    private static string ErrorText(Exception ex)
    {
        if (ex is ArgumentException ae && ae.ParamName != null)
            return ex.Message.Replace($" (Parameter '{ae.ParamName}')", "");
        return ex.Message;
    }

    // Зчитує рядок і перетворює його на значення; повторює введення при FormatException
    private static T ReadValue<T>(string prompt, Func<string, T> parse)
    {
        while (true)
        {
            Console.Write($"{prompt} ---> ");
            try
            {
                return parse(Console.ReadLine()?.Trim() ?? "");
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ErrorText(ex));
            }
        }
    }

    // ---------- перетворення рядка у значення (перевірка формату) ----------

    private static DateTime ParseDate(string s)
    {
        if (!DateTime.TryParseExact(s, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            throw new FormatException("Error: date must be in format dd.MM.yyyy.");
        return date;
    }

    private static double ParseDouble(string s)
    {
        if (!double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            throw new FormatException("Error: value must be a number.");
        return value;
    }

    private static int ParseInt(string s)
    {
        if (!int.TryParse(s, out int value))
            throw new FormatException("Error: value must be an integer.");
        return value;
    }

    private static SportType ParseSport(string s)
    {
        if (int.TryParse(s, out int number))
            return (SportType)(number - 1);   // перевірка IsDefined — у властивості Sport
        if (Enum.TryParse(s, true, out SportType sport))
            return sport;
        throw new FormatException("Error: there is no such sport in the list.");
    }

    private static bool ParseYesNo(string s)
    {
        s = s.ToLower();
        if (s == "y" || s == "yes") return true;
        if (s == "n" || s == "no") return false;
        throw new FormatException("Error: enter 'y' or 'n'.");
    }

    private static string SportList()
    {
        return string.Join(", ", Enum.GetValues<SportType>().Select((s, i) => $"{i + 1}-{s}"));
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} ({min}..{max}) ---> ");
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Error: enter an integer from {min} to {max}.");
        }
    }

    private static SportType ReadSport()
    {
        while (true)
        {
            Console.WriteLine("Sports: " + SportList());
            Console.Write("Enter sport (number or name) ---> ");
            try
            {
                SportType sport = ParseSport(Console.ReadLine()?.Trim() ?? "");
                if (Enum.IsDefined(sport)) return sport;
                Console.WriteLine("Error: there is no such sport in the list.");
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    // ======================= 1. ADD =======================

    private static void AddAthleteMenu()
    {
        if (athletes.Count >= capacity)
        {
            Console.WriteLine($"Error: the register is full ({capacity} of {capacity}). Delete an athlete first.");
            return;
        }

        Console.WriteLine("1 - Manual input");
        Console.WriteLine("2 - Automatic (random) input");
        Console.WriteLine("3 - From string (TryParse)");
        Console.Write("Choose mode ---> ");
        string mode = Console.ReadLine()?.Trim();

        Athlete athlete;
        if (mode == "1") athlete = CreateManually();
        else if (mode == "2") athlete = CreateRandomly();
        else if (mode == "3")
        {
            athlete = CreateFromString();
            if (athlete == null) return;
        }
        else
        {
            Console.WriteLine("Unknown mode. Athlete is not added.");
            return;
        }

        if (AddAthlete(athletes, athlete, capacity))
            Console.WriteLine($"Athlete {athlete.Name} is added ({athletes.Count} of {capacity}).");
        else
            Console.WriteLine($"Error: the register is full ({capacity} of {capacity}).");
    }

    // Ручне введення: кожне значення одразу перевіряється статичним методом Athlete.Validate...
    private static Athlete CreateManually()
    {
        string name = ReadValue($"Enter name ({Athlete.MinNameLength}-{Athlete.MaxNameLength} Latin letters)",
            v => { Athlete.ValidateName(v); return v; });
        DateTime birthDate = ReadValue("Enter birth date (dd.MM.yyyy)",
            v => { DateTime d = ParseDate(v); Athlete.ValidateBirthDate(d); return d; });
        Console.WriteLine("Sports: " + SportList());
        SportType sport = ReadValue("Enter sport (number or name)",
            v => { SportType sp = ParseSport(v); Athlete.ValidateSport(sp); return sp; });
        double weight = ReadValue($"Enter weight, kg ({Athlete.MinWeight}..{Athlete.MaxWeight})",
            v => { double w = ParseDouble(v); Athlete.ValidateWeight(w); return w; });
        int medals = ReadValue($"Enter number of medals (0..{Athlete.MaxMedals})",
            v => { int m = ParseInt(v); Athlete.ValidateMedals(m); return m; });
        bool isPro = ReadValue("Is professional? (y/n)", ParseYesNo);
        Console.Write("Enter country (Enter - keep default 'Ukraine') ---> ");
        string country = Console.ReadLine()?.Trim();

        Athlete a = CreateWithRandomConstructor(name, birthDate, sport, weight, medals, isPro);
        if (!string.IsNullOrEmpty(country)) a.Country = country;
        return a;
    }

    // Додавання об'єкта з рядка за допомогою Athlete.TryParse
    private static Athlete CreateFromString()
    {
        Console.WriteLine("Format: Name;dd.MM.yyyy;Sport;Weight;Medals;IsProfessional;Country");
        Console.WriteLine("Example: Oleksandr Usyk;17.01.1987;Boxing;90.5;12;True;Ukraine");
        Console.Write("Enter string ---> ");
        string line = Console.ReadLine();
        if (Athlete.TryParse(line, out Athlete athlete))
        {
            Console.WriteLine("String is successfully converted by Athlete.TryParse().");
            return athlete;
        }
        Console.WriteLine("Error: Athlete.TryParse() failed - the string has wrong format or invalid values. Athlete is not added.");
        return null;
    }

    // Створення об'єкта випадково обраним конструктором
    private static Athlete CreateWithRandomConstructor(string name, DateTime birthDate, SportType sport, double weight, int medals, bool isPro)
    {
        Athlete a;
        switch (random.Next(4))
        {
            case 0:
                a = new Athlete { Name = name, BirthDate = birthDate, Sport = sport, Weight = weight, Medals = medals, IsProfessional = isPro };
                Console.WriteLine("Constructor used: Athlete() + object initializer.");
                break;
            case 1:
                a = new Athlete(name, sport) { BirthDate = birthDate, Weight = weight, Medals = medals, IsProfessional = isPro };
                Console.WriteLine("Constructor used: Athlete(name, sport) + object initializer.");
                break;
            case 2:
                a = new Athlete(name, birthDate, sport) { Weight = weight, Medals = medals, IsProfessional = isPro };
                Console.WriteLine("Constructor used: Athlete(name, birthDate, sport) + object initializer.");
                break;
            default:
                a = new Athlete(name, birthDate, sport, weight, medals, isPro);
                Console.WriteLine("Constructor used: Athlete(name, birthDate, sport, weight, medals, isProfessional).");
                break;
        }
        return a;
    }

    private static Athlete CreateRandomly()
    {
        (string Name, SportType Sport)[] samples =
        {
            ("Andriy Shevchenko", SportType.Football), ("Mykhailo Mudryk", SportType.Football),
            ("Artem Pustovyi", SportType.Basketball), ("Alex Len", SportType.Basketball),
            ("Marta Kostyuk", SportType.Tennis), ("Dayana Yastremska", SportType.Tennis),
            ("Mykhailo Romanchuk", SportType.Swimming), ("Vasyl Lomachenko", SportType.Boxing),
            ("Yaroslava Mahuchikh", SportType.Athletics), ("Bohdan Bondarenko", SportType.Athletics)
        };
        var sample = samples[random.Next(samples.Length)];
        Console.WriteLine("Athlete is generated automatically.");
        return CreateWithRandomConstructor(sample.Name,
            new DateTime(random.Next(1975, 2010), random.Next(1, 13), random.Next(1, 29)),
            sample.Sport, 50 + random.NextDouble() * 60, random.Next(0, 31), random.Next(2) == 1);
    }

    // ======================= 2. SHOW =======================

    private static void ShowAll()
    {
        if (athletes.Count == 0)
        {
            Console.WriteLine("The register is empty. There are no athletes to show.");
            Console.WriteLine($"Athlete objects created (Athlete.Counter): {Athlete.Counter}");
            return;
        }
        Console.WriteLine($"All athletes ({athletes.Count} of {capacity}):");
        PrintTable(athletes);
        Console.WriteLine($"Athlete objects created (Athlete.Counter): {Athlete.Counter}");
    }

    private static void PrintTable(List<Athlete> list)
    {
        string line = new string('-', 127);
        Console.WriteLine(line);
        Console.WriteLine($"| {"#",2} | {"Name",-20} | {"Birth date",-10} | {"Age",3} | {"Category",-8} | {"Sport",-10} | {"Weight",6} | " +
                          $"{"Medals",6} | {"Pro",3} | {"Country",-8} | {"Energy",6} | {"Hours",5} |");
        Console.WriteLine(line);
        foreach (Athlete a in list)
        {
            Console.WriteLine($"| {GetNumber(athletes, a),2} | {a.Name,-20} | {a.BirthDate,-10:dd.MM.yyyy} | {a.Age,3} | {a.Category,-8} | {a.Sport,-10} | " +
                              $"{a.Weight.ToString("F1", CultureInfo.InvariantCulture),6} | {a.Medals,6} | {(a.IsProfessional ? "yes" : "no"),3} | " +
                              $"{Short(a.Country, 8),-8} | {a.Energy,6} | {a.TrainingHours,5} |");
        }
        Console.WriteLine(line);
    }

    private static string Short(string s, int max)
    {
        return s.Length <= max ? s : s.Substring(0, max - 1) + ".";
    }

    // ======================= 3. FIND =======================

    private static void FindAthleteMenu()
    {
        if (athletes.Count == 0)
        {
            Console.WriteLine("The register is empty. Nothing to search.");
            return;
        }
        Console.WriteLine("Search by:");
        Console.WriteLine("1 - Name");
        Console.WriteLine("2 - Sport");
        Console.Write("Your choice ---> ");
        string choice = Console.ReadLine()?.Trim();

        List<Athlete> found;
        if (choice == "1")
        {
            Console.Write("Enter name (or part of name) ---> ");
            found = FindByName(athletes, Console.ReadLine());
        }
        else if (choice == "2")
        {
            found = FindBySport(athletes, ReadSport());
        }
        else
        {
            Console.WriteLine("Unknown search type.");
            return;
        }

        if (found.Count == 0)
        {
            Console.WriteLine("No athletes found.");
            return;
        }
        Console.WriteLine($"Found athletes: {found.Count}");
        PrintTable(found);
    }

    // ======================= 4. BEHAVIOR =======================

    private static void DemonstrateBehavior()
    {
        if (athletes.Count == 0)
        {
            Console.WriteLine("The register is empty. Add an athlete first.");
            return;
        }
        ShowAll();
        int number = ReadInt("Enter athlete number", 1, athletes.Count);
        Athlete a = athletes[number - 1];

        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine($"--- Behavior of {a.Name} (energy {a.Energy}, hours {a.TrainingHours}, medals {a.Medals}) ---");
            Console.WriteLine("1 - Train()                     [overload: 1 hour]");
            Console.WriteLine("2 - Train(hours)");
            Console.WriteLine("3 - Train(hours, intensity)     [overload: intensity 1..3]");
            Console.WriteLine("4 - Rest()                      [overload: 8 hours]");
            Console.WriteLine("5 - Rest(hours)");
            Console.WriteLine("6 - CanCompete()");
            Console.WriteLine("7 - Compete(opponentRating)");
            Console.WriteLine("8 - Compete(Athlete opponent)   [overload]");
            Console.WriteLine("9 - Computed properties: Age, Category, Rating");
            Console.WriteLine("0 - Back to main menu");
            Console.Write("Your choice ---> ");
            string choice = Console.ReadLine()?.Trim();
            try
            {
                switch (choice)
                {
                    case "1":
                        PrintTraining(a.Train(), a, 1);
                        break;
                    case "2":
                        Console.Write("Training hours (1..10) ---> ");
                        int hours = ParseInt(Console.ReadLine()?.Trim() ?? "");
                        PrintTraining(a.Train(hours), a, hours);
                        break;
                    case "3":
                        Console.Write("Training hours (1..10) ---> ");
                        int h = ParseInt(Console.ReadLine()?.Trim() ?? "");
                        Console.Write("Intensity (1..3) ---> ");
                        int intensity = ParseInt(Console.ReadLine()?.Trim() ?? "");
                        PrintTraining(a.Train(h, intensity), a, h);
                        break;
                    case "4":
                        a.Rest();
                        Console.WriteLine($"Athlete has slept 8 hours. Energy = {a.Energy}.");
                        break;
                    case "5":
                        Console.Write("Rest hours (1..24) ---> ");
                        int restHours = ParseInt(Console.ReadLine()?.Trim() ?? "");
                        a.Rest(restHours);
                        Console.WriteLine($"Athlete has rested. Energy = {a.Energy}.");
                        break;
                    case "6":
                        Console.WriteLine(a.CanCompete() ? "Athlete is ready to compete." : "Athlete is too tired to compete.");
                        break;
                    case "7":
                        if (!a.CanCompete())
                        {
                            Console.WriteLine("Athlete is too tired to compete (energy < 30).");
                            break;
                        }
                        Console.Write("Opponent rating ---> ");
                        int opponentRating = ParseInt(Console.ReadLine()?.Trim() ?? "");
                        PrintCompetition(a, opponentRating, a.Rating, a.Compete(opponentRating));
                        break;
                    case "8":
                        if (!a.CanCompete())
                        {
                            Console.WriteLine("Athlete is too tired to compete (energy < 30).");
                            break;
                        }
                        ShowAll();
                        int opponentNumber = ReadInt("Opponent number", 1, athletes.Count);
                        Athlete opponent = athletes[opponentNumber - 1];
                        int ratingBefore = a.Rating;
                        int opponentRatingValue = opponent.Rating;
                        bool result = a.Compete(opponent);
                        Console.WriteLine($"{a.Name} vs {opponent.Name}:");
                        PrintCompetition(a, opponentRatingValue, ratingBefore, result);
                        break;
                    case "9":
                        Console.WriteLine($"Age = {a.Age}, Category = {a.Category}, Rating = {a.Rating}");
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Unknown item.");
                        break;
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ErrorText(ex));
            }
        }
    }

    // ======================= 6. STATIC METHODS =======================

    private static void DemonstrateStatic()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("--- Static members of class Athlete ---");
            Console.WriteLine("1 - Athlete.Counter (static property)");
            Console.WriteLine("2 - Athlete.MinAge (static property: get / set)");
            Console.WriteLine("3 - Athlete.IsOlympicCandidate(athlete)");
            Console.WriteLine("4 - Athlete.GetStronger(first, second)");
            Console.WriteLine("5 - Athlete.Parse(string)");
            Console.WriteLine("6 - Athlete.TryParse(string, out athlete)");
            Console.WriteLine("7 - ToString() of all athletes");
            Console.WriteLine("0 - Back to main menu");
            Console.Write("Your choice ---> ");
            string choice = Console.ReadLine()?.Trim();
            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Athlete.Counter = {Athlete.Counter} (objects in register: {athletes.Count})");
                        break;
                    case "2":
                        Console.WriteLine($"Athlete.MinAge = {Athlete.MinAge}");
                        Console.Write("Enter new minimal age (5..18, Enter - keep) ---> ");
                        string ageText = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(ageText))
                        {
                            Athlete.MinAge = ParseInt(ageText);
                            Console.WriteLine($"Athlete.MinAge = {Athlete.MinAge}. Now new athletes must be {Athlete.MinAge}+ years old.");
                        }
                        break;
                    case "3":
                        if (!HasAthletes()) break;
                        ShowAll();
                        Athlete candidate = athletes[ReadInt("Athlete number", 1, athletes.Count) - 1];
                        Console.WriteLine(Athlete.IsOlympicCandidate(candidate)
                            ? $"{candidate.Name} IS an Olympic candidate."
                            : $"{candidate.Name} is NOT an Olympic candidate (needs: professional, age 16..40, 10+ medals).");
                        break;
                    case "4":
                        if (!HasAthletes()) break;
                        ShowAll();
                        Athlete first = athletes[ReadInt("First athlete number", 1, athletes.Count) - 1];
                        Athlete second = athletes[ReadInt("Second athlete number", 1, athletes.Count) - 1];
                        Athlete stronger = Athlete.GetStronger(first, second);
                        Console.WriteLine($"{first.Name} (rating {first.Rating}) vs {second.Name} (rating {second.Rating}) -> stronger: {stronger.Name}");
                        break;
                    case "5":
                        Console.Write("Enter string for Athlete.Parse ---> ");
                        Athlete parsed = Athlete.Parse(Console.ReadLine());
                        Console.WriteLine($"Parse OK: {parsed.Name}, {parsed.Sport}, age {parsed.Age}, rating {parsed.Rating}");
                        Console.WriteLine($"ToString(): {parsed}");
                        break;
                    case "6":
                        Console.Write("Enter string for Athlete.TryParse ---> ");
                        bool ok = Athlete.TryParse(Console.ReadLine(), out Athlete result);
                        Console.WriteLine(ok
                            ? $"TryParse returned True: {result}"
                            : "TryParse returned False, out athlete = null");
                        break;
                    case "7":
                        if (!HasAthletes()) break;
                        foreach (Athlete item in athletes)
                            Console.WriteLine($"{GetNumber(athletes, item)}. {item}");
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Unknown item.");
                        break;
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ErrorText(ex));
            }
        }
    }

    private static bool HasAthletes()
    {
        if (athletes.Count > 0) return true;
        Console.WriteLine("The register is empty. Add an athlete first.");
        return false;
    }

    // ======================= 5. DELETE =======================

    private static void DeleteAthleteMenu()
    {
        if (athletes.Count == 0)
        {
            Console.WriteLine("The register is empty. Nothing to delete.");
            return;
        }
        Console.WriteLine("Delete by:");
        Console.WriteLine("1 - Number in the table");
        Console.WriteLine("2 - Sport (all athletes of this sport)");
        Console.Write("Your choice ---> ");
        string choice = Console.ReadLine()?.Trim();

        if (choice == "1")
        {
            ShowAll();
            Console.Write($"Enter number (1..{athletes.Count}) ---> ");
            int.TryParse(Console.ReadLine(), out int number);
            Athlete athlete = GetByNumber(athletes, number);
            if (athlete == null || !RemoveByNumber(athletes, number))
            {
                Console.WriteLine("No athlete with such number found.");
                return;
            }
            Console.WriteLine($"Athlete #{number} ({athlete.Name}) is deleted.");
        }
        else if (choice == "2")
        {
            SportType sport = ReadSport();
            int removed = RemoveBySport(athletes, sport);
            Console.WriteLine(removed == 0
                ? $"No athletes of sport {sport} found."
                : $"Deleted athletes: {removed}.");
        }
        else
        {
            Console.WriteLine("Unknown delete type.");
        }
    }

    private static void PrintTraining(bool done, Athlete a, int hours)
    {
        if (done)
            Console.WriteLine($"Training is done. Energy = {a.Energy}, total hours = {a.TrainingHours}.");
        else
            Console.WriteLine($"Not enough energy for {hours} h of training (energy = {a.Energy}). Have a rest!");
    }

    private static void PrintCompetition(Athlete a, int opponentRating, int rating, bool win)
    {
        Console.WriteLine(win
            ? $"VICTORY! Rating {rating} > {opponentRating}. Medals = {a.Medals}."
            : $"Defeat. Rating {rating} <= {opponentRating}. Medals = {a.Medals}.");
    }

    // ======================= 7-9. FILES (NEW in Lab-7) =======================

    private static string ReadFileName(string extension)
    {
        Console.Write($"Enter file name (*{extension}) ---> ");
        string path = Console.ReadLine()?.Trim() ?? "";
        if (path.Length > 0 && !path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            path += extension;
        return path;
    }

    private static void SaveMenu()
    {
        if (athletes.Count == 0)
        {
            Console.WriteLine("The collection is empty. Nothing to save.");
            return;
        }
        Console.WriteLine("1 - Save to *.csv");
        Console.WriteLine("2 - Save to *.json");
        Console.Write("Your choice ---> ");
        string choice = Console.ReadLine()?.Trim();
        try
        {
            if (choice == "1")
            {
                string path = ReadFileName(".csv");
                int saved = SaveToCsv(athletes, path);
                Console.WriteLine($"Saved {saved} athletes. Check out the CSV file at: {Path.GetFullPath(path)}");
            }
            else if (choice == "2")
            {
                string path = ReadFileName(".json");
                int saved = SaveToJson(athletes, path);
                Console.WriteLine($"Saved {saved} athletes. Check out the JSON file at: {Path.GetFullPath(path)}");
            }
            else
            {
                Console.WriteLine("Unknown item.");
            }
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
        {
            Console.WriteLine($"Saving error: {ErrorText(ex)}");
        }
    }

    private static void LoadMenu()
    {
        Console.WriteLine("1 - Load from *.csv");
        Console.WriteLine("2 - Load from *.json");
        Console.Write("Your choice ---> ");
        string choice = Console.ReadLine()?.Trim();
        try
        {
            List<Athlete> loaded;
            int skipped = 0;
            if (choice == "1")
            {
                loaded = ReadFromCsv(ReadFileName(".csv"), out skipped);
            }
            else if (choice == "2")
            {
                loaded = ReadFromJson(ReadFileName(".json"));
            }
            else
            {
                Console.WriteLine("Unknown item.");
                return;
            }

            int added = AddLoaded(athletes, loaded, capacity);
            Console.WriteLine($"Deserialized athletes: {loaded.Count}" + (choice == "1" ? $", skipped invalid lines: {skipped}" : "") + ".");
            Console.WriteLine($"Added to the collection: {added}" +
                              (added < loaded.Count ? $" (not added because of the limit N = {capacity}: {loaded.Count - added})" : "") + ".");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Reading error: file is not found.");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Reading JSON file error: {ex.Message}");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
        {
            Console.WriteLine($"Reading error: {ErrorText(ex)}");
        }
    }

    private static void ClearMenu()
    {
        int removed = ClearAll(athletes);
        Console.WriteLine($"The collection is cleared. Removed athletes: {removed}. Athlete.Counter = {Athlete.Counter}.");
    }
}
