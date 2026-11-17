using System.Globalization;
using SportApp;

// ================== Lab-2. Інкапсуляція, властивості ==================
// Перевірки обмежень перенесено з Program.cs у секції set властивостей класу Athlete.
// Основна програма лише зчитує дані, присвоює їх властивостям і обробляє exceptions.

Random random = new Random();

Console.WriteLine("=== SPORT CLUB: athletes register (Lab-2) ===");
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

// Повторює введення, доки присвоєння властивості не пройде без exception
void ReadProperty(string prompt, Action<string> assign)
{
    while (true)
    {
        Console.Write($"{prompt} ---> ");
        string input = Console.ReadLine() ?? "";
        try
        {
            assign(input.Trim());  // set
            return;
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

Athlete CreateManually()
{
    Athlete a = new Athlete();
    ReadProperty($"Enter name ({Athlete.MinNameLength}-{Athlete.MaxNameLength} Latin letters)", s => a.Name = s);
    ReadProperty("Enter birth date (dd.MM.yyyy)", s => a.BirthDate = ParseDate(s));
    Console.WriteLine("Sports: " + SportList());
    ReadProperty("Enter sport (number or name)", s => a.Sport = ParseSport(s));
    ReadProperty($"Enter weight, kg ({Athlete.MinWeight}..{Athlete.MaxWeight})", s => a.Weight = ParseDouble(s));
    ReadProperty($"Enter number of medals (0..{Athlete.MaxMedals})", s => a.Medals = ParseInt(s));
    ReadProperty("Is professional? (y/n)", s => a.IsProfessional = ParseYesNo(s));
    Console.Write($"Enter country (Enter - keep default '{a.Country}') ---> ");
    string country = Console.ReadLine()?.Trim();
    if (!string.IsNullOrEmpty(country)) a.Country = country;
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
    Athlete a = new Athlete();
    a.Name = sample.Name;
    a.BirthDate = new DateTime(random.Next(1975, 2010), random.Next(1, 13), random.Next(1, 29));
    a.Sport = sample.Sport;
    a.Weight = 50 + random.NextDouble() * 60;
    a.Medals = random.Next(0, 31);
    a.IsProfessional = random.Next(2) == 1;
    Console.WriteLine("Athlete is generated automatically.");
    return a;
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
        Console.WriteLine("1 - Train(hours)");
        Console.WriteLine("2 - Rest(hours)");
        Console.WriteLine("3 - CanCompete()");
        Console.WriteLine("4 - Compete(opponentRating)");
        Console.WriteLine("5 - Computed properties: Age, Category, Rating");
        Console.WriteLine("6 - Change weight (property with checks)");
        Console.WriteLine("0 - Back to main menu");
        Console.Write("Your choice ---> ");
        string choice = Console.ReadLine()?.Trim();
        try
        {
            switch (choice)
            {
                case "1":
                    Console.Write("Training hours (1..10) ---> ");
                    int hours = ParseInt(Console.ReadLine()?.Trim() ?? "");
                    if (a.Train(hours))
                        Console.WriteLine($"Training is done. Energy = {a.Energy}, total hours = {a.TrainingHours}.");
                    else
                        Console.WriteLine($"Not enough energy for {hours} h of training (energy = {a.Energy}). Have a rest!");
                    break;
                case "2":
                    Console.Write("Rest hours (1..24) ---> ");
                    int restHours = ParseInt(Console.ReadLine()?.Trim() ?? "");
                    a.Rest(restHours);
                    Console.WriteLine($"Athlete has rested. Energy = {a.Energy}.");
                    break;
                case "3":
                    Console.WriteLine(a.CanCompete() ? "Athlete is ready to compete." : "Athlete is too tired to compete.");
                    break;
                case "4":
                    if (!a.CanCompete())
                    {
                        Console.WriteLine("Athlete is too tired to compete (energy < 30).");
                        break;
                    }
                    Console.Write("Opponent rating ---> ");
                    int opponent = ParseInt(Console.ReadLine()?.Trim() ?? "");
                    int rating = a.Rating;
                    bool win = a.Compete(opponent);
                    Console.WriteLine(win
                        ? $"VICTORY! Rating {rating} > {opponent}. Medals = {a.Medals}."
                        : $"Defeat. Rating {rating} <= {opponent}. Medals = {a.Medals}.");
                    break;
                case "5":
                    Console.WriteLine($"Age = {a.Age}, Category = {a.Category}, Rating = {a.Rating}");
                    break;
                case "6":
                    Console.Write($"New weight, kg ({Athlete.MinWeight}..{Athlete.MaxWeight}) ---> ");
                    a.Weight = ParseDouble(Console.ReadLine()?.Trim() ?? "");
                    Console.WriteLine($"Weight is changed: {a.Weight} kg.");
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

void RemoveAt(int index)
{
    for (int i = index; i < count - 1; i++)
        athletes[i] = athletes[i + 1];
    athletes[count - 1] = null;
    count--;
}
