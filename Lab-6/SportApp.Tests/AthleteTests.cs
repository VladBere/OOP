using SportApp;

namespace SportApp.Tests;

// Unit-тести класу Athlete (Lab-5). Кожен тест побудовано за шаблоном AAA (Arrange, Act, Assert).
[TestClass]
public class AthleteTests
{
    private Athlete athlete;

    [TestInitialize]
    public void Setup()
    {
        Athlete.MinAge = 10;
        athlete = new Athlete("Oleksandr Usyk", new DateTime(1987, 1, 17), SportType.Boxing, 90.5, 12, true);
    }

    [TestCleanup]
    public void Cleanup()
    {
        athlete = null;
        Athlete.MinAge = 10;   // відновлення статичного стану
    }

    // ===================== Конструктори =====================

    [TestMethod]
    public void Constructor_WithoutParameters_SetsDefaultValues()
    {
        // Arrange + Act
        Athlete a = new Athlete();

        // Assert
        Assert.AreEqual("No Name", a.Name);
        Assert.AreEqual(new DateTime(2000, 1, 1), a.BirthDate);
        Assert.AreEqual(SportType.Football, a.Sport);
        Assert.AreEqual(70.0, a.Weight);
        Assert.AreEqual(0, a.Medals);
        Assert.IsFalse(a.IsProfessional);
        Assert.AreEqual("Ukraine", a.Country);
        Assert.AreEqual(Athlete.MaxEnergy, a.Energy);
        Assert.AreEqual(0, a.TrainingHours);
    }

    [TestMethod]
    public void Constructor_WithObjectInitializer_SetsGivenValues()
    {
        // Arrange + Act
        Athlete a = new Athlete { Name = "Marta Kostyuk", Sport = SportType.Tennis, Medals = 5 };

        // Assert
        Assert.AreEqual("Marta Kostyuk", a.Name);
        Assert.AreEqual(SportType.Tennis, a.Sport);
        Assert.AreEqual(5, a.Medals);
    }

    [TestMethod]
    public void Constructor_NameAndSport_UsesDefaultsForOtherValues()
    {
        // Act
        Athlete a = new Athlete("Alex Len", SportType.Basketball);

        // Assert
        Assert.AreEqual("Alex Len", a.Name);
        Assert.AreEqual(SportType.Basketball, a.Sport);
        Assert.AreEqual(new DateTime(2000, 1, 1), a.BirthDate);
        Assert.AreEqual(70.0, a.Weight);
    }

    [TestMethod]
    public void Constructor_NameBirthDateSport_SetsValues()
    {
        // Arrange
        DateTime birthDate = new DateTime(1994, 9, 12);

        // Act
        Athlete a = new Athlete("Elina Svitolina", birthDate, SportType.Tennis);

        // Assert
        Assert.AreEqual(birthDate, a.BirthDate);
        Assert.AreEqual(0, a.Medals);
        Assert.IsFalse(a.IsProfessional);
    }

    [TestMethod]
    public void Constructor_AllParameters_SetsAllValues()
    {
        // Assert (об'єкт створено в Setup)
        Assert.AreEqual("Oleksandr Usyk", athlete.Name);
        Assert.AreEqual(new DateTime(1987, 1, 17), athlete.BirthDate);
        Assert.AreEqual(SportType.Boxing, athlete.Sport);
        Assert.AreEqual(90.5, athlete.Weight);
        Assert.AreEqual(12, athlete.Medals);
        Assert.IsTrue(athlete.IsProfessional);
    }

    [TestMethod]
    public void Constructor_ValidValues_IncrementsCounter()
    {
        // Arrange
        int before = Athlete.Counter;

        // Act
        _ = new Athlete("Alex Len", SportType.Basketball);

        // Assert
        Assert.AreEqual(before + 1, Athlete.Counter);
    }

    [TestMethod]
    public void Constructor_InvalidValues_DoesNotIncrementCounter()
    {
        // Arrange
        int before = Athlete.Counter;

        // Act
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => new Athlete("Alex Len", new DateTime(1993, 6, 16), SportType.Basketball, 500, 0, false));

        // Assert
        Assert.AreEqual(before, Athlete.Counter);
    }

    // ===================== Властивості (секції set) =====================

    [TestMethod]
    [DataRow("Ivan")]
    [DataRow("Al")]
    [DataRow("Anna-Maria Kovalenko")]
    [DataRow("  Taras Bulba  ")]
    public void Name_ValidValue_IsSet(string name)
    {
        // Act
        athlete.Name = name;

        // Assert
        Assert.AreEqual(name.Trim(), athlete.Name);
    }

    [TestMethod]
    [DataRow("A")]
    [DataRow("Ivan123")]
    [DataRow("Ivan_Petrenko")]
    [DataRow("Іван")]
    [DataRow("Abcdefghijklmnopqrstu")]
    public void Name_InvalidValue_ThrowsArgumentException(string name)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentException>(() => athlete.Name = name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Name_Null_ThrowsArgumentNullException()
    {
        // Act
        athlete.Name = null;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Name_Whitespace_ThrowsArgumentNullException()
    {
        // Act
        athlete.Name = "   ";
    }

    [TestMethod]
    public void BirthDate_BoundaryValues_AreSet()
    {
        // Arrange
        DateTime oldest = Athlete.MinBirthDate;
        DateTime youngest = DateTime.Today.AddYears(-Athlete.MinAge);

        // Act + Assert
        athlete.BirthDate = oldest;
        Assert.AreEqual(oldest, athlete.BirthDate);
        athlete.BirthDate = youngest;
        Assert.AreEqual(youngest, athlete.BirthDate);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void BirthDate_BeforeMinDate_ThrowsArgumentOutOfRangeException()
    {
        // Act
        athlete.BirthDate = new DateTime(1949, 12, 31);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void BirthDate_YoungerThanMinAge_ThrowsArgumentOutOfRangeException()
    {
        // Act
        athlete.BirthDate = DateTime.Today.AddYears(-Athlete.MinAge).AddDays(1);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Sport_UndefinedValue_ThrowsArgumentException()
    {
        // Act
        athlete.Sport = (SportType)99;
    }

    [TestMethod]
    [DataRow(30.0, 30.0)]
    [DataRow(200.0, 200.0)]
    [DataRow(75.56, 75.6)]
    public void Weight_ValidValue_IsSetAndRounded(double value, double expected)
    {
        // Act
        athlete.Weight = value;

        // Assert
        Assert.AreEqual(expected, athlete.Weight, 1e-9);
    }

    [TestMethod]
    [DataRow(29.9)]
    [DataRow(200.1)]
    [DataRow(-5.0)]
    [DataRow(double.NaN)]
    public void Weight_InvalidValue_ThrowsArgumentOutOfRangeException(double value)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => athlete.Weight = value);
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(501)]
    public void Medals_InvalidValue_ThrowsArgumentOutOfRangeException(int medals)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => athlete.Medals = medals);
    }

    [TestMethod]
    public void Country_DefaultValue_IsUkraine()
    {
        // Assert
        Assert.AreEqual("Ukraine", athlete.Country);
    }

    // ===================== Обчислювальні властивості =====================

    [TestMethod]
    [DataRow(12, "Junior")]
    [DataRow(17, "Junior")]
    [DataRow(18, "Senior")]
    [DataRow(34, "Senior")]
    [DataRow(35, "Veteran")]
    public void AgeAndCategory_DependOnBirthDate(int years, string expectedCategory)
    {
        // Arrange
        athlete.BirthDate = DateTime.Today.AddYears(-years);

        // Act
        int age = athlete.Age;
        string category = athlete.Category;

        // Assert
        Assert.AreEqual(years, age);
        Assert.AreEqual(expectedCategory, category);
    }

    [TestMethod]
    public void Age_BirthdayTomorrow_IsOneYearLess()
    {
        // Arrange
        athlete.BirthDate = DateTime.Today.AddYears(-20).AddDays(1);

        // Act + Assert
        Assert.AreEqual(19, athlete.Age);
    }

    [TestMethod]
    public void Rating_ProfessionalWithMedals_IsCalculated()
    {
        // Arrange: 12 медалей * 2 + 0 годин + 20 (профі) + 100 / 10
        int expected = 12 * 2 + 0 + 20 + 10;

        // Act
        int actual = athlete.Rating;

        // Assert
        Assert.AreEqual(expected, actual);
    }

    // ===================== Train =====================

    [TestMethod]
    public void Train_WithoutParameters_TrainsOneHour()
    {
        // Act
        bool result = athlete.Train();

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(90, athlete.Energy);
        Assert.AreEqual(1, athlete.TrainingHours);
    }

    [TestMethod]
    [DataRow(1, 90, 1)]
    [DataRow(5, 50, 5)]
    [DataRow(10, 0, 10)]
    public void Train_Hours_EnoughEnergy_ReducesEnergyAndAddsHours(int hours, int expectedEnergy, int expectedHours)
    {
        // Act
        bool result = athlete.Train(hours);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(expectedEnergy, athlete.Energy);
        Assert.AreEqual(expectedHours, athlete.TrainingHours);
    }

    [TestMethod]
    public void Train_Hours_NotEnoughEnergy_ReturnsFalseAndKeepsState()
    {
        // Arrange
        athlete.Train(8);                     // енергія 20

        // Act
        bool result = athlete.Train(3);       // потрібно 30

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(20, athlete.Energy);
        Assert.AreEqual(8, athlete.TrainingHours);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    public void Train_InvalidHours_ThrowsArgumentOutOfRangeException(int hours)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => athlete.Train(hours));
    }

    [TestMethod]
    [DataRow(2, 1, 80, 2)]
    [DataRow(2, 3, 40, 6)]
    [DataRow(3, 3, 10, 9)]
    public void Train_HoursAndIntensity_MultipliesCostAndHours(int hours, int intensity, int expectedEnergy, int expectedHours)
    {
        // Act
        bool result = athlete.Train(hours, intensity);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(expectedEnergy, athlete.Energy);
        Assert.AreEqual(expectedHours, athlete.TrainingHours);
    }

    [TestMethod]
    public void Train_HoursAndIntensity_NotEnoughEnergy_ReturnsFalse()
    {
        // Act
        bool result = athlete.Train(4, 3);    // потрібно 120

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(100, athlete.Energy);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(4)]
    public void Train_InvalidIntensity_ThrowsArgumentOutOfRangeException(int intensity)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => athlete.Train(1, intensity));
    }

    // ===================== Rest =====================

    [TestMethod]
    public void Rest_WithoutParameters_RestoresEnergyToMaximum()
    {
        // Arrange
        athlete.Train(10);                    // енергія 0

        // Act
        athlete.Rest();                       // 8 год * 15 = 120 -> максимум 100

        // Assert
        Assert.AreEqual(Athlete.MaxEnergy, athlete.Energy);
    }

    [TestMethod]
    [DataRow(1, 15)]
    [DataRow(4, 60)]
    [DataRow(24, 100)]
    public void Rest_Hours_RestoresEnergy(int hours, int expectedEnergy)
    {
        // Arrange
        athlete.Train(10);                    // енергія 0

        // Act
        athlete.Rest(hours);

        // Assert
        Assert.AreEqual(expectedEnergy, athlete.Energy);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Rest_InvalidHours_ThrowsArgumentOutOfRangeException()
    {
        // Act
        athlete.Rest(25);
    }

    // ===================== CanCompete / Compete =====================

    [TestMethod]
    public void CanCompete_EnoughEnergy_ReturnsTrue()
    {
        // Arrange
        athlete.Train(7);                     // енергія 30

        // Act + Assert
        Assert.IsTrue(athlete.CanCompete());
    }

    [TestMethod]
    public void CanCompete_LowEnergy_ReturnsFalse()
    {
        // Arrange
        athlete.Train(8);                     // енергія 20

        // Act + Assert
        Assert.IsFalse(athlete.CanCompete());
    }

    [TestMethod]
    public void Compete_StrongerThanOpponent_WinsAndGetsMedal()
    {
        // Arrange (рейтинг 54)
        int opponentRating = 40;

        // Act
        bool result = athlete.Compete(opponentRating);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(13, athlete.Medals);
        Assert.AreEqual(70, athlete.Energy);
    }

    [TestMethod]
    [DataRow(54)]
    [DataRow(100)]
    public void Compete_NotStrongerThanOpponent_Loses(int opponentRating)
    {
        // Act
        bool result = athlete.Compete(opponentRating);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(12, athlete.Medals);
        Assert.AreEqual(70, athlete.Energy);
    }

    [TestMethod]
    public void Compete_Tired_ReturnsFalseWithoutChanges()
    {
        // Arrange
        athlete.Train(8);                     // енергія 20

        // Act
        bool result = athlete.Compete(0);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(12, athlete.Medals);
        Assert.AreEqual(20, athlete.Energy);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Compete_NegativeOpponentRating_ThrowsArgumentOutOfRangeException()
    {
        // Act
        athlete.Compete(-1);
    }

    [TestMethod]
    public void Compete_MaxMedals_DoesNotExceedLimit()
    {
        // Arrange
        athlete.Medals = Athlete.MaxMedals;

        // Act
        bool result = athlete.Compete(0);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(Athlete.MaxMedals, athlete.Medals);
    }

    [TestMethod]
    public void Compete_WithWeakerAthlete_Wins()
    {
        // Arrange
        Athlete opponent = new Athlete("Alex Len", SportType.Basketball);   // рейтинг 10

        // Act
        bool result = athlete.Compete(opponent);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(13, athlete.Medals);
    }

    [TestMethod]
    public void Compete_WithStrongerAthlete_Loses()
    {
        // Arrange
        Athlete opponent = new Athlete("Elina Svitolina", new DateTime(1994, 9, 12), SportType.Tennis, 60, 40, true); // рейтинг 110

        // Act
        bool result = athlete.Compete(opponent);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(12, athlete.Medals);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Compete_NullOpponent_ThrowsArgumentNullException()
    {
        // Act
        athlete.Compete((Athlete)null);
    }

    [TestMethod]
    public void Compete_WithHimself_ThrowsArgumentException()
    {
        // Act + Assert
        ArgumentException ex = Assert.ThrowsException<ArgumentException>(() => athlete.Compete(athlete));
        StringAssert.Contains(ex.Message, "himself");
    }

    // ===================== ToString / Parse / TryParse =====================

    [TestMethod]
    public void ToString_ReturnsValuesSeparatedBySemicolon()
    {
        // Arrange
        string expected = "Oleksandr Usyk;17.01.1987;Boxing;90.5;12;True;Ukraine";

        // Act
        string actual = athlete.ToString();

        // Assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Parse_ValidString_ReturnsAthlete()
    {
        // Arrange
        string s = " Marta Kostyuk ; 28.06.2002 ; tennis ; 58 ; 3 ; false ; Ukraine ";

        // Act
        Athlete a = Athlete.Parse(s);

        // Assert
        Assert.IsNotNull(a);
        Assert.AreEqual("Marta Kostyuk", a.Name);
        Assert.AreEqual(new DateTime(2002, 6, 28), a.BirthDate);
        Assert.AreEqual(SportType.Tennis, a.Sport);
        Assert.AreEqual(58.0, a.Weight);
        Assert.AreEqual(3, a.Medals);
        Assert.IsFalse(a.IsProfessional);
        Assert.AreEqual("Ukraine", a.Country);
    }

    [TestMethod]
    public void Parse_ToStringResult_ReturnsEqualAthlete()
    {
        // Act
        Athlete copy = Athlete.Parse(athlete.ToString());

        // Assert
        Assert.AreNotSame(athlete, copy);
        Assert.AreEqual(athlete.ToString(), copy.ToString());
    }

    [TestMethod]
    [DataRow("Tom;01.01.2000;Football;70;1;False")]
    [DataRow("Tom;01.01.2000;Football;70;1;False;Ukraine;extra")]
    [DataRow("Tom;2000-01-01;Football;70;1;False;Ukraine")]
    [DataRow("Tom;01.01.2000;Chess;70;1;False;Ukraine")]
    [DataRow("Tom;01.01.2000;1;70;1;False;Ukraine")]
    [DataRow("Tom;01.01.2000;Football;heavy;1;False;Ukraine")]
    [DataRow("Tom;01.01.2000;Football;70;one;False;Ukraine")]
    [DataRow("Tom;01.01.2000;Football;70;1;maybe;Ukraine")]
    [DataRow("Tom;01.01.2000;Football;70;1;False;")]
    public void Parse_WrongFormat_ThrowsFormatException(string s)
    {
        // Act + Assert
        Assert.ThrowsException<FormatException>(() => Athlete.Parse(s));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Parse_NullOrEmpty_ThrowsArgumentNullException(string s)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentNullException>(() => Athlete.Parse(s));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Parse_ValueOutOfRange_ThrowsArgumentOutOfRangeException()
    {
        // Act
        Athlete.Parse("Tom;01.01.2000;Football;700;1;False;Ukraine");
    }

    [TestMethod]
    public void TryParse_ValidString_ReturnsTrueAndAthlete()
    {
        // Act
        bool result = Athlete.TryParse("Alex Len;16.06.1993;Basketball;113;2;True;Ukraine", out Athlete a);

        // Assert
        Assert.IsTrue(result);
        Assert.IsNotNull(a);
        Assert.AreEqual(SportType.Basketball, a.Sport);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("Tom;01.01.2000;Football")]
    [DataRow("T;01.01.2000;Football;70;1;False;Ukraine")]
    [DataRow("Tom;01.01.2000;Football;70;-1;False;Ukraine")]
    public void TryParse_InvalidString_ReturnsFalseAndNull(string s)
    {
        // Act
        bool result = Athlete.TryParse(s, out Athlete a);

        // Assert
        Assert.IsFalse(result);
        Assert.IsNull(a);
    }

    // ===================== Статичні члени =====================

    [TestMethod]
    [DataRow(true, 12, true)]
    [DataRow(false, 12, false)]
    [DataRow(true, 9, false)]
    public void IsOlympicCandidate_DependsOnProfessionalAndMedals(bool isPro, int medals, bool expected)
    {
        // Arrange
        athlete.BirthDate = DateTime.Today.AddYears(-30);
        athlete.IsProfessional = isPro;
        athlete.Medals = medals;

        // Act
        bool actual = Athlete.IsOlympicCandidate(athlete);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [DataRow(15, false)]
    [DataRow(16, true)]
    [DataRow(40, true)]
    [DataRow(41, false)]
    public void IsOlympicCandidate_DependsOnAge(int age, bool expected)
    {
        // Arrange
        athlete.BirthDate = DateTime.Today.AddYears(-age);

        // Act + Assert
        Assert.AreEqual(expected, Athlete.IsOlympicCandidate(athlete));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void IsOlympicCandidate_Null_ThrowsArgumentNullException()
    {
        // Act
        Athlete.IsOlympicCandidate(null);
    }

    [TestMethod]
    public void GetStronger_ReturnsAthleteWithHigherRating()
    {
        // Arrange
        Athlete weaker = new Athlete("Alex Len", SportType.Basketball);

        // Act
        Athlete first = Athlete.GetStronger(athlete, weaker);
        Athlete second = Athlete.GetStronger(weaker, athlete);

        // Assert
        Assert.AreSame(athlete, first);
        Assert.AreSame(athlete, second);
    }

    [TestMethod]
    public void GetStronger_EqualRating_ReturnsFirst()
    {
        // Arrange
        Athlete a = new Athlete("Alex Len", SportType.Basketball);
        Athlete b = new Athlete("Artem Pustovyi", SportType.Basketball);

        // Act
        Athlete result = Athlete.GetStronger(a, b);

        // Assert
        Assert.AreSame(a, result);
    }

    [TestMethod]
    public void GetStronger_SecondNull_ThrowsWithParamNameSecond()
    {
        // Act
        var ex = Assert.ThrowsException<ArgumentNullException>(() => Athlete.GetStronger(athlete, null));

        // Assert
        Assert.AreEqual("second", ex.ParamName);
    }

    [TestMethod]
    public void GetStronger_FirstNull_ThrowsWithParamNameFirst()
    {
        // Act
        var ex = Assert.ThrowsException<ArgumentNullException>(() => Athlete.GetStronger(null, athlete));

        // Assert
        Assert.AreEqual("first", ex.ParamName);
    }

    [TestMethod]
    [DataRow(5)]
    [DataRow(18)]
    public void MinAge_ValidValue_IsSet(int value)
    {
        // Act
        Athlete.MinAge = value;

        // Assert
        Assert.AreEqual(value, Athlete.MinAge);
    }

    [TestMethod]
    [DataRow(4)]
    [DataRow(19)]
    public void MinAge_InvalidValue_ThrowsArgumentOutOfRangeException(int value)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => Athlete.MinAge = value);
        Assert.AreEqual(10, Athlete.MinAge);
    }

    [TestMethod]
    public void MinAge_Increased_AffectsBirthDateValidation()
    {
        // Arrange
        Athlete.MinAge = 16;
        DateTime fourteenYearsAgo = DateTime.Today.AddYears(-14);

        // Act + Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => Athlete.ValidateBirthDate(fourteenYearsAgo));
    }

    [TestMethod]
    public void ValidateMethods_ValidValues_DoNotThrow()
    {
        // Act (якщо буде exception — тест не пройде)
        Athlete.ValidateName("Ivan Petrenko");
        Athlete.ValidateBirthDate(new DateTime(2000, 1, 1));
        Athlete.ValidateSport(SportType.Swimming);
        Athlete.ValidateWeight(80);
        Athlete.ValidateMedals(0);

        // Assert
        Assert.IsTrue(true);
    }

    [TestMethod]
    public void ValidateMethods_InvalidValues_ThrowWithParamName()
    {
        // Act
        var nameEx = Assert.ThrowsException<ArgumentException>(() => Athlete.ValidateName("1"));
        var sportEx = Assert.ThrowsException<ArgumentException>(() => Athlete.ValidateSport((SportType)(-1)));
        var weightEx = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Athlete.ValidateWeight(0));
        var medalsEx = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Athlete.ValidateMedals(1000));

        // Assert
        Assert.AreEqual(nameof(Athlete.Name), nameEx.ParamName);
        Assert.AreEqual(nameof(Athlete.Sport), sportEx.ParamName);
        Assert.AreEqual(nameof(Athlete.Weight), weightEx.ParamName);
        Assert.AreEqual(nameof(Athlete.Medals), medalsEx.ParamName);
    }
}
