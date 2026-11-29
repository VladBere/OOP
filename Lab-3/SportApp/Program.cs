using System.Globalization;
using SportApp;

// ================== Lab-3. Конструктори, перевантаження (overloading) ==================
// Перевірки обмежень перенесено з Program.cs у секції set властивостей класу Athlete.
// Основна програма лише зчитує дані, присвоює їх властивостям і обробляє exceptions.

Random random = new Random();

Console.WriteLine("=== SPORT CLUB: athletes register (Lab-3) ===");
int capacity = ReadCapacity();
Athlete[] athletes = new Athlete[capacity];
int count = 0;

bool exit = false;
while (!exit)
{
    PrintMenu();
    string choice = Console.ReadLine()?.Trim();
    Console.WriteLine();
    switch (choice)
    {
        case "1": AddAthlete(); break;
        case "2": ShowAll(); break;
        case "3": FindAthlete(); break;
        case "4": DemonstrateBehavior(); break;
        case "5": DeleteAthlete(); break;
        case "0":
            exit = true;
            Console.WriteLine("Goodbye!");
            break;
        default:
            Console.WriteLine("Unknown menu item. Try again.");
            break;
    }
}

// ======================= MENU =======================

void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("---------------- MENU ----------------");
    Console.WriteLine("1 - Add athlete");
    Console.WriteLine("2 - Show all athletes");
    Console.WriteLine("3 - Find athlete");
    Console.WriteLine("4 - Demonstrate behavior");
    Console.WriteLine("5 - Delete athlete");
    Console.WriteLine("0 - Exit");
    Console.Write("Your choice ---> ");
}

int ReadCapacity()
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
string ErrorText(Exception ex)
{
    if (ex is ArgumentException ae && ae.ParamName != null)
        return ex.Message.Replace($" (Parameter '{ae.ParamName}')", "");
    return ex.Message;
}

// Зчитує рядок і перетворює його на значення; повторює введення при FormatException
T ReadValue<T>(string prompt, Func<string, T> parse)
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
    }
}

string ReadText(string prompt)
{
    Console.Write($"{prompt} ---> ");
    return Console.ReadLine()?.Trim() ?? "";
}

// ---------- перетворення рядка у значення (перевірка формату) ----------

DateTime ParseDate(string s)
{
    if (!DateTime.TryParseExact(s, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        throw new FormatException("Error: date must be in format dd.MM.yyyy.");
    return date;
}

double ParseDouble(string s)
{
    if (!double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
        throw new FormatException("Error: value must be a number.");
    return value;
}

int ParseInt(string s)
{
    if (!int.TryParse(s, out int value))
        throw new FormatException("Error: value must be an integer.");
    return value;
}

SportType ParseSport(string s)
{
    if (int.TryParse(s, out int number))
        return (SportType)(number - 1);   // перевірка IsDefined — у властивості Sport
    if (Enum.TryParse(s, true, out SportType sport))
        return sport;
    throw new FormatException("Error: there is no such sport in the list.");
}

bool ParseYesNo(string s)
{
    s = s.ToLower();
    if (s == "y" || s == "yes") return true;
    if (s == "n" || s == "no") return false;
    throw new FormatException("Error: enter 'y' or 'n'.");
}

string SportList()
{
    return string.Join(", ", Enum.GetValues<SportType>().Select((s, i) => $"{i + 1}-{s}"));
}

int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write($"{prompt} ({min}..{max}) ---> ");
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            return value;
        Console.WriteLine($"Error: enter an integer from {min} to {max}.");
    }
}

SportType ReadSport()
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

void AddAthlete()
{
    if (count >= capacity)
    {
        Console.WriteLine($"Error: the register is full ({capacity} of {capacity}). Delete an athlete first.");
        return;
    }

    Console.WriteLine("1 - Manual input");
    Console.WriteLine("2 - Automatic (random) input");
    Console.Write("Choose mode ---> ");
    string mode = Console.ReadLine()?.Trim();

    Athlete athlete;
    if (mode == "1") athlete = CreateManually();
    else if (mode == "2") athlete = CreateRandomly();
    else
    {
        Console.WriteLine("Unknown mode. Athlete is not added.");
        return;
    }

    athletes[count] = athlete;
    count++;
    Console.WriteLine($"Athlete {athlete.Name} is added ({count} of {capacity}).");
}

// Ручне введення: спочатку зчитуються значення (перевірка формату),
// потім об'єкт створюється випадково обраним конструктором.
// Якщо властивість згенерувала exception — повторно вводиться саме те значення (ParamName).
Athlete CreateManually()
{
    string name = ReadText($"Enter name ({Athlete.MinNameLength}-{Athlete.MaxNameLength} Latin letters)");
    DateTime birthDate = ReadValue("Enter birth date (dd.MM.yyyy)", ParseDate);
    Console.WriteLine("Sports: " + SportList());
    SportType sport = ReadValue("Enter sport (number or name)", ParseSport);
    double weight = ReadValue($"Enter weight, kg ({Athlete.MinWeight}..{Athlete.MaxWeight})", ParseDouble);
    int medals = ReadValue($"Enter number of medals (0..{Athlete.MaxMedals})", ParseInt);
    bool isPro = ReadValue("Is professional? (y/n)", ParseYesNo);
    Console.Write("Enter country (Enter - keep default 'Ukraine') ---> ");
    string country = Console.ReadLine()?.Trim();

    while (true)
    {
        try
        {
            Athlete a = CreateWithRandomConstructor(name, birthDate, sport, weight, medals, isPro);
            if (!string.IsNullOrEmpty(country)) a.Country = country;
            return a;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ErrorText(ex) + " Please re-enter this value.");
            switch (ex.ParamName)
            {
                case nameof(Athlete.Name):
                    name = ReadText($"Enter name ({Athlete.MinNameLength}-{Athlete.MaxNameLength} Latin letters)");
                    break;
                case nameof(Athlete.BirthDate):
                    birthDate = ReadValue("Enter birth date (dd.MM.yyyy)", ParseDate);
                    break;
                case nameof(Athlete.Sport):
                    Console.WriteLine("Sports: " + SportList());
                    sport = ReadValue("Enter sport (number or name)", ParseSport);
                    break;
                case nameof(Athlete.Weight):
                    weight = ReadValue($"Enter weight, kg ({Athlete.MinWeight}..{Athlete.MaxWeight})", ParseDouble);
                    break;
                case nameof(Athlete.Medals):
                    medals = ReadValue($"Enter number of medals (0..{Athlete.MaxMedals})", ParseInt);
                    break;
                default:
                    throw;
            }
        }
    }
}

// Створення об'єкта випадково обраним конструктором (NEW in Lab-3)
Athlete CreateWithRandomConstructor(string name, DateTime birthDate, SportType sport, double weight, int medals, bool isPro)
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

Athlete CreateRandomly()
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

void ShowAll()
{
    if (count == 0)
    {
        Console.WriteLine("The register is empty. There are no athletes to show.");
        return;
    }
    Console.WriteLine($"All athletes ({count} of {capacity}):");
    PrintTable(athletes.Take(count).ToArray(), Enumerable.Range(1, count).ToArray());
}

void PrintTable(Athlete[] list, int[] numbers)
{
    string line = new string('-', 127);
    Console.WriteLine(line);
    Console.WriteLine($"| {"#",2} | {"Name",-20} | {"Birth date",-10} | {"Age",3} | {"Category",-8} | {"Sport",-10} | {"Weight",6} | " +
                      $"{"Medals",6} | {"Pro",3} | {"Country",-8} | {"Energy",6} | {"Hours",5} |");
    Console.WriteLine(line);
    for (int i = 0; i < list.Length; i++)
    {
        Athlete a = list[i];
        Console.WriteLine($"| {numbers[i],2} | {a.Name,-20} | {a.BirthDate,-10:dd.MM.yyyy} | {a.Age,3} | {a.Category,-8} | {a.Sport,-10} | " +
                          $"{a.Weight.ToString("F1", CultureInfo.InvariantCulture),6} | {a.Medals,6} | {(a.IsProfessional ? "yes" : "no"),3} | " +
                          $"{Short(a.Country, 8),-8} | {a.Energy,6} | {a.TrainingHours,5} |");
    }
    Console.WriteLine(line);
}

string Short(string s, int max)
{
    return s.Length <= max ? s : s.Substring(0, max - 1) + ".";
}

// ======================= 3. FIND =======================

void FindAthlete()
{
    if (count == 0)
    {
        Console.WriteLine("The register is empty. Nothing to search.");
        return;
    }
    Console.WriteLine("Search by:");
    Console.WriteLine("1 - Name");
    Console.WriteLine("2 - Sport");
    Console.Write("Your choice ---> ");
    string choice = Console.ReadLine()?.Trim();

    List<Athlete> found = new List<Athlete>();
    List<int> numbers = new List<int>();

    if (choice == "1")
    {
        Console.Write("Enter name (or part of name) ---> ");
        string text = Console.ReadLine()?.Trim() ?? "";
        for (int i = 0; i < count; i++)
        {
            if (text.Length > 0 && athletes[i].Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                found.Add(athletes[i]);
                numbers.Add(i + 1);
            }
        }
    }
    else if (choice == "2")
    {
        SportType sport = ReadSport();
        for (int i = 0; i < count; i++)
        {
            if (athletes[i].Sport == sport)
            {
                found.Add(athletes[i]);
                numbers.Add(i + 1);
            }
        }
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
    PrintTable(found.ToArray(), numbers.ToArray());
}

// ======================= 4. BEHAVIOR =======================

void DemonstrateBehavior()
{
    if (count == 0)
    {
        Console.WriteLine("The register is empty. Add an athlete first.");
        return;
    }
    ShowAll();
    int number = ReadInt("Enter athlete number", 1, count);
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
                    int opponentNumber = ReadInt("Opponent number", 1, count);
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

// ======================= 5. DELETE =======================

void DeleteAthlete()
{
    if (count == 0)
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
        Console.Write($"Enter number (1..{count}) ---> ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > count)
        {
            Console.WriteLine("No athlete with such number found.");
            return;
        }
        string name = athletes[number - 1].Name;
        RemoveAt(number - 1);
        Console.WriteLine($"Athlete #{number} ({name}) is deleted.");
    }
    else if (choice == "2")
    {
        SportType sport = ReadSport();
        int removed = 0;
        for (int i = count - 1; i >= 0; i--)
        {
            if (athletes[i].Sport == sport)
            {
                RemoveAt(i);
                removed++;
            }
        }
        Console.WriteLine(removed == 0
            ? $"No athletes of sport {sport} found."
            : $"Deleted athletes: {removed}.");
    }
    else
    {
        Console.WriteLine("Unknown delete type.");
    }
}

void PrintTraining(bool done, Athlete a, int hours)
{
    if (done)
        Console.WriteLine($"Training is done. Energy = {a.Energy}, total hours = {a.TrainingHours}.");
    else
        Console.WriteLine($"Not enough energy for {hours} h of training (energy = {a.Energy}). Have a rest!");
}

void PrintCompetition(Athlete a, int opponentRating, int rating, bool win)
{
    Console.WriteLine(win
        ? $"VICTORY! Rating {rating} > {opponentRating}. Medals = {a.Medals}."
        : $"Defeat. Rating {rating} <= {opponentRating}. Medals = {a.Medals}.");
}

void RemoveAt(int index)
{
    for (int i = index; i < count - 1; i++)
        athletes[i] = athletes[i + 1];
    athletes[count - 1] = null;
    count--;
}
