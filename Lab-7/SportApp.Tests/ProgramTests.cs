using SportApp;

namespace SportApp.Tests;

// Unit-тести методів основної програми, що не залежать від введення/виведення (Lab-6)
[TestClass]
public class ProgramTests
{
    private List<Athlete> athletes;
    private Athlete usyk;
    private Athlete lomachenko;
    private Athlete svitolina;

    [TestInitialize]
    public void Setup()
    {
        usyk = new Athlete("Oleksandr Usyk", new DateTime(1987, 1, 17), SportType.Boxing, 90.5, 12, true);
        lomachenko = new Athlete("Vasyl Lomachenko", new DateTime(1988, 2, 17), SportType.Boxing, 61.2, 9, true);
        svitolina = new Athlete("Elina Svitolina", new DateTime(1994, 9, 12), SportType.Tennis, 60.3, 20, false);
        athletes = new List<Athlete> { usyk, lomachenko, svitolina };
    }

    [TestCleanup]
    public void Cleanup()
    {
        athletes.Clear();
        athletes = null;
    }

    // ===================== AddAthlete =====================

    [TestMethod]
    public void AddAthlete_FreeSpace_AddsToEndAndReturnsTrue()
    {
        // Arrange
        Athlete newAthlete = new Athlete("Alex Len", SportType.Basketball);

        // Act
        bool result = Program.AddAthlete(athletes, newAthlete, 5);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(4, athletes.Count);
        Assert.AreSame(newAthlete, athletes[3]);
    }

    [TestMethod]
    [DataRow(3)]
    [DataRow(2)]
    public void AddAthlete_ListIsFull_ReturnsFalseAndDoesNotAdd(int maxCount)
    {
        // Arrange
        Athlete newAthlete = new Athlete("Alex Len", SportType.Basketball);

        // Act
        bool result = Program.AddAthlete(athletes, newAthlete, maxCount);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(3, athletes.Count);
        CollectionAssert.DoesNotContain(athletes, newAthlete);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AddAthlete_NullAthlete_ThrowsArgumentNullException()
    {
        // Act
        Program.AddAthlete(athletes, null, 5);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AddAthlete_NullList_ThrowsArgumentNullException()
    {
        // Act
        Program.AddAthlete(null, usyk, 5);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void AddAthlete_NonPositiveMaxCount_ThrowsArgumentOutOfRangeException()
    {
        // Act
        Program.AddAthlete(new List<Athlete>(), usyk, 0);
    }

    // ===================== FindByName =====================

    [TestMethod]
    [DataRow("Usyk", 1)]
    [DataRow("usyk", 1)]
    [DataRow("  OLEKS ", 1)]
    [DataRow("o", 3)]
    [DataRow("Messi", 0)]
    public void FindByName_ReturnsAllMatches(string text, int expectedCount)
    {
        // Act
        List<Athlete> found = Program.FindByName(athletes, text);

        // Assert
        Assert.AreEqual(expectedCount, found.Count);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public void FindByName_EmptyText_ReturnsEmptyList(string text)
    {
        // Act
        List<Athlete> found = Program.FindByName(athletes, text);

        // Assert
        Assert.IsNotNull(found);
        Assert.AreEqual(0, found.Count);
    }

    [TestMethod]
    public void FindByName_FoundAthlete_IsTheSameObject()
    {
        // Act
        List<Athlete> found = Program.FindByName(athletes, "Svitolina");

        // Assert
        Assert.AreSame(svitolina, found[0]);
    }

    // ===================== FindBySport =====================

    [TestMethod]
    public void FindBySport_SeveralAthletes_ReturnsAllOfThisSport()
    {
        // Act
        List<Athlete> found = Program.FindBySport(athletes, SportType.Boxing);

        // Assert
        CollectionAssert.AreEqual(new List<Athlete> { usyk, lomachenko }, found);
    }

    [TestMethod]
    public void FindBySport_NoAthletes_ReturnsEmptyList()
    {
        // Act
        List<Athlete> found = Program.FindBySport(athletes, SportType.Swimming);

        // Assert
        Assert.AreEqual(0, found.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void FindBySport_NullList_ThrowsArgumentNullException()
    {
        // Act
        Program.FindBySport(null, SportType.Boxing);
    }

    // ===================== GetByNumber / GetNumber =====================

    [TestMethod]
    public void GetByNumber_ValidNumber_ReturnsAthlete()
    {
        // Act
        Athlete a = Program.GetByNumber(athletes, 2);

        // Assert
        Assert.AreSame(lomachenko, a);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(4)]
    [DataRow(-1)]
    public void GetByNumber_InvalidNumber_ReturnsNull(int number)
    {
        // Act + Assert
        Assert.IsNull(Program.GetByNumber(athletes, number));
    }

    [TestMethod]
    public void GetNumber_ExistingAndMissingAthlete()
    {
        // Arrange
        Athlete stranger = new Athlete("Alex Len", SportType.Basketball);

        // Act + Assert
        Assert.AreEqual(3, Program.GetNumber(athletes, svitolina));
        Assert.AreEqual(0, Program.GetNumber(athletes, stranger));
    }

    // ===================== RemoveByNumber =====================

    [TestMethod]
    public void RemoveByNumber_ValidNumber_RemovesAthlete()
    {
        // Act
        bool result = Program.RemoveByNumber(athletes, 1);

        // Assert
        Assert.IsTrue(result);
        Assert.AreEqual(2, athletes.Count);
        CollectionAssert.DoesNotContain(athletes, usyk);
        Assert.AreSame(lomachenko, athletes[0]);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(4)]
    public void RemoveByNumber_InvalidNumber_ReturnsFalse(int number)
    {
        // Act
        bool result = Program.RemoveByNumber(athletes, number);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(3, athletes.Count);
    }

    // ===================== RemoveBySport =====================

    [TestMethod]
    [DataRow(SportType.Boxing, 2, 1)]
    [DataRow(SportType.Tennis, 1, 2)]
    [DataRow(SportType.Football, 0, 3)]
    public void RemoveBySport_RemovesAllOfThisSport(SportType sport, int expectedRemoved, int expectedLeft)
    {
        // Act
        int removed = Program.RemoveBySport(athletes, sport);

        // Assert
        Assert.AreEqual(expectedRemoved, removed);
        Assert.AreEqual(expectedLeft, athletes.Count);
        Assert.IsFalse(athletes.Exists(a => a.Sport == sport));
    }

    [TestMethod]
    public void RemoveBySport_EmptyList_ReturnsZero()
    {
        // Act
        int removed = Program.RemoveBySport(new List<Athlete>(), SportType.Boxing);

        // Assert
        Assert.AreEqual(0, removed);
    }

    // ===================== Перевірка аргументів =====================

    [TestMethod]
    public void CollectionMethods_NullList_ThrowArgumentNullException()
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentNullException>(() => Program.FindByName(null, "Usyk"));
        Assert.ThrowsException<ArgumentNullException>(() => Program.GetByNumber(null, 1));
        Assert.ThrowsException<ArgumentNullException>(() => Program.GetNumber(null, usyk));
        Assert.ThrowsException<ArgumentNullException>(() => Program.RemoveByNumber(null, 1));
        Assert.ThrowsException<ArgumentNullException>(() => Program.RemoveBySport(null, SportType.Boxing));
    }
}
