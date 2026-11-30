using Newtonsoft.Json;
using SportApp;

namespace SportApp.Tests;

// Unit-тести серіалізації / десеріалізації колекції у файли *.csv і *.json (Lab-7)
[TestClass]
public class SerializationTests
{
    private List<Athlete> athletes;
    private string directory;

    [TestInitialize]
    public void Setup()
    {
        athletes = new List<Athlete>
        {
            new Athlete("Oleksandr Usyk", new DateTime(1987, 1, 17), SportType.Boxing, 90.5, 12, true),
            new Athlete("Elina Svitolina", new DateTime(1994, 9, 12), SportType.Tennis, 60.3, 20, false) { Country = "UA" },
            new Athlete("Mykhailo Romanchuk", new DateTime(1996, 8, 7), SportType.Swimming, 80, 7, true)
        };
        directory = Path.Combine(Path.GetTempPath(), "SportAppTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
    }

    [TestCleanup]
    public void Cleanup()
    {
        athletes = null;
        if (Directory.Exists(directory))
            Directory.Delete(directory, true);
    }

    private string FilePath(string name) => Path.Combine(directory, name);

    // ===================== CSV =====================

    [TestMethod]
    public void SaveToCsv_WritesHeaderAndOneLinePerAthlete()
    {
        // Arrange
        string path = FilePath("test.csv");

        // Act
        int saved = Program.SaveToCsv(athletes, path);
        string[] lines = File.ReadAllLines(path);

        // Assert
        Assert.AreEqual(3, saved);
        Assert.AreEqual(4, lines.Length);
        Assert.AreEqual(Program.CsvHeader, lines[0]);
        Assert.AreEqual("Oleksandr Usyk;17.01.1987;Boxing;90.5;12;True;Ukraine", lines[1]);
    }

    [TestMethod]
    public void SaveToCsv_EmptyList_WritesOnlyHeader()
    {
        // Arrange
        string path = FilePath("empty.csv");

        // Act
        int saved = Program.SaveToCsv(new List<Athlete>(), path);

        // Assert
        Assert.AreEqual(0, saved);
        CollectionAssert.AreEqual(new[] { Program.CsvHeader }, File.ReadAllLines(path));
    }

    [TestMethod]
    public void SaveAndReadCsv_RestoresAllAthletes()
    {
        // Arrange
        string path = FilePath("roundtrip.csv");
        Program.SaveToCsv(athletes, path);

        // Act
        List<Athlete> loaded = Program.ReadFromCsv(path, out int skipped);

        // Assert
        Assert.AreEqual(0, skipped);
        Assert.AreEqual(athletes.Count, loaded.Count);
        for (int i = 0; i < athletes.Count; i++)
            Assert.AreEqual(athletes[i].ToString(), loaded[i].ToString());
    }

    [TestMethod]
    public void ReadFromCsv_BrokenLines_AreSkipped()
    {
        // Arrange: рядки 2 і 4 «побиті» (пропущене значення, неправильний тип даних)
        string path = FilePath("broken.csv");
        File.WriteAllLines(path, new[]
        {
            Program.CsvHeader,
            "Oleksandr Usyk;17.01.1987;Boxing;90.5;12;True;Ukraine",
            "Elina Svitolina;12.09.1994;Tennis;;20;False;Ukraine",
            "Mykhailo Romanchuk;07.08.1996;Swimming;80;7;True;Ukraine",
            "Vasyl Lomachenko;17.02.1988;Boxing;61.2;nine;True;Ukraine",
            "",
            "Alex Len;16.06.1993;Basketball;113;2;False;Ukraine"
        });

        // Act
        List<Athlete> loaded = Program.ReadFromCsv(path, out int skipped);

        // Assert
        Assert.AreEqual(3, loaded.Count);
        Assert.AreEqual(2, skipped);
        Assert.AreEqual("Alex Len", loaded[2].Name);
    }

    [TestMethod]
    [DataRow("Tom")]
    [DataRow("Tom;01.01.2000;Football;70;1;False")]
    [DataRow("T;01.01.2000;Football;70;1;False;Ukraine")]
    [DataRow("Tom;01.01.1900;Football;70;1;False;Ukraine")]
    [DataRow("Tom;01.01.2000;Golf;70;1;False;Ukraine")]
    public void ReadFromCsv_InvalidLine_IsSkipped(string line)
    {
        // Arrange
        string path = FilePath("invalid.csv");
        File.WriteAllLines(path, new[] { Program.CsvHeader, line });

        // Act
        List<Athlete> loaded = Program.ReadFromCsv(path, out int skipped);

        // Assert
        Assert.AreEqual(0, loaded.Count);
        Assert.AreEqual(1, skipped);
    }

    [TestMethod]
    public void ReadFromCsv_ValidLines_IncrementCounter()
    {
        // Arrange
        string path = FilePath("counter.csv");
        Program.SaveToCsv(athletes, path);
        int before = Athlete.Counter;

        // Act
        Program.ReadFromCsv(path, out _);

        // Assert
        Assert.AreEqual(before + 3, Athlete.Counter);
    }

    [TestMethod]
    [ExpectedException(typeof(FileNotFoundException))]
    public void ReadFromCsv_MissingFile_ThrowsFileNotFoundException()
    {
        // Act
        Program.ReadFromCsv(FilePath("missing.csv"), out _);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public void CsvMethods_EmptyFileName_ThrowArgumentNullException(string path)
    {
        // Act + Assert
        Assert.ThrowsException<ArgumentNullException>(() => Program.SaveToCsv(athletes, path));
        Assert.ThrowsException<ArgumentNullException>(() => Program.ReadFromCsv(path, out _));
    }

    // ===================== JSON =====================

    [TestMethod]
    public void SaveToJson_WritesArrayWithRenamedMainProperties()
    {
        // Arrange
        string path = FilePath("test.json");

        // Act
        int saved = Program.SaveToJson(athletes, path);
        string json = File.ReadAllText(path);

        // Assert
        Assert.AreEqual(3, saved);
        StringAssert.StartsWith(json.TrimStart(), "[");
        StringAssert.Contains(json, "\"full_name\": \"Oleksandr Usyk\"");
        StringAssert.Contains(json, "\"discipline\": \"Boxing\"");
        StringAssert.Contains(json, "\"medals_count\": 12");
        Assert.IsFalse(json.Contains("Country"), "Country must not be serialized");
        Assert.IsFalse(json.Contains("Energy"), "Energy must not be serialized");
        Assert.IsFalse(json.Contains("\"Name\""), "Property must be renamed");
    }

    [TestMethod]
    public void SaveAndReadJson_RestoresMainProperties()
    {
        // Arrange
        string path = FilePath("roundtrip.json");
        Program.SaveToJson(athletes, path);

        // Act
        List<Athlete> loaded = Program.ReadFromJson(path);

        // Assert
        Assert.AreEqual(athletes.Count, loaded.Count);
        for (int i = 0; i < athletes.Count; i++)
        {
            Assert.AreEqual(athletes[i].Name, loaded[i].Name);
            Assert.AreEqual(athletes[i].BirthDate, loaded[i].BirthDate);
            Assert.AreEqual(athletes[i].Sport, loaded[i].Sport);
            Assert.AreEqual(athletes[i].Weight, loaded[i].Weight);
            Assert.AreEqual(athletes[i].Medals, loaded[i].Medals);
            Assert.AreEqual(athletes[i].IsProfessional, loaded[i].IsProfessional);
        }
        Assert.AreEqual("Ukraine", loaded[1].Country);   // не серіалізується -> значення за замовчуванням
    }

    [TestMethod]
    public void ReadFromJson_EmptyArray_ReturnsEmptyList()
    {
        // Arrange
        string path = FilePath("empty.json");
        File.WriteAllText(path, "[]");

        // Act
        List<Athlete> loaded = Program.ReadFromJson(path);

        // Assert
        Assert.AreEqual(0, loaded.Count);
    }

    [TestMethod]
    public void ReadFromJson_NullContent_ReturnsEmptyList()
    {
        // Arrange
        string path = FilePath("null.json");
        File.WriteAllText(path, "null");

        // Act
        List<Athlete> loaded = Program.ReadFromJson(path);

        // Assert
        Assert.IsNotNull(loaded);
        Assert.AreEqual(0, loaded.Count);
    }

    [TestMethod]
    public void ReadFromJson_InvalidJson_ThrowsJsonException()
    {
        // Arrange
        string path = FilePath("invalid.json");
        File.WriteAllText(path, "[ { \"full_name\": \"Tom\", ");

        // Act
        Exception caught = null;
        try
        {
            Program.ReadFromJson(path);
        }
        catch (Exception ex)
        {
            caught = ex;
        }

        // Assert
        Assert.IsNotNull(caught);
        Assert.IsInstanceOfType(caught, typeof(JsonException));
    }

    [TestMethod]
    public void ReadFromJson_InvalidValue_ThrowsJsonException()
    {
        // Arrange: вага 500 не проходить перевірку у властивості Weight
        string path = FilePath("bad_value.json");
        File.WriteAllText(path, "[ { \"full_name\": \"Tom Smith\", \"weight_kg\": 500 } ]");

        // Act
        Exception caught = null;
        try
        {
            Program.ReadFromJson(path);
        }
        catch (Exception ex)
        {
            caught = ex;
        }

        // Assert
        Assert.IsNotNull(caught);
        Assert.IsInstanceOfType(caught, typeof(JsonException));
    }

    [TestMethod]
    public void ReadFromJson_InvalidValue_DoesNotIncrementCounter()
    {
        // Arrange
        string path = FilePath("bad_counter.json");
        File.WriteAllText(path, "[ { \"full_name\": \"Tom Smith\", \"weight_kg\": 500 } ]");
        int before = Athlete.Counter;

        // Act
        try { Program.ReadFromJson(path); } catch (JsonException) { }

        // Assert
        Assert.AreEqual(before, Athlete.Counter);
    }

    [TestMethod]
    [ExpectedException(typeof(FileNotFoundException))]
    public void ReadFromJson_MissingFile_ThrowsFileNotFoundException()
    {
        // Act
        Program.ReadFromJson(FilePath("missing.json"));
    }

    [TestMethod]
    public void ReadFromJson_IncrementsCounterForEveryObject()
    {
        // Arrange
        string path = FilePath("counter.json");
        Program.SaveToJson(athletes, path);
        int before = Athlete.Counter;

        // Act
        Program.ReadFromJson(path);

        // Assert
        Assert.AreEqual(before + 3, Athlete.Counter);
    }

    // ===================== AddLoaded / ClearAll =====================

    [TestMethod]
    [DataRow(10, 3, 6)]
    [DataRow(4, 1, 4)]
    [DataRow(3, 0, 3)]
    public void AddLoaded_AddsToNonEmptyListUpToLimit(int maxCount, int expectedAdded, int expectedCount)
    {
        // Arrange
        List<Athlete> loaded = new List<Athlete>
        {
            new Athlete("Alex Len", SportType.Basketball),
            new Athlete("Marta Kostyuk", SportType.Tennis),
            new Athlete("Andriy Shevchenko", SportType.Football)
        };

        // Act
        int added = Program.AddLoaded(athletes, loaded, maxCount);

        // Assert
        Assert.AreEqual(expectedAdded, added);
        Assert.AreEqual(expectedCount, athletes.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AddLoaded_NullLoaded_ThrowsArgumentNullException()
    {
        // Act
        Program.AddLoaded(athletes, null, 10);
    }

    [TestMethod]
    public void ClearAll_RemovesAllAndResetsCounter()
    {
        // Act
        int removed = Program.ClearAll(athletes);

        // Assert
        Assert.AreEqual(3, removed);
        Assert.AreEqual(0, athletes.Count);
        Assert.AreEqual(0, Athlete.Counter);
    }

    [TestMethod]
    public void FileAndCollectionMethods_NullArguments_ThrowArgumentNullException()
    {
        // Arrange
        string path = FilePath("null_args.json");

        // Act + Assert
        Assert.ThrowsException<ArgumentNullException>(() => Program.SaveToCsv(null, FilePath("x.csv")));
        Assert.ThrowsException<ArgumentNullException>(() => Program.SaveToJson(null, path));
        Assert.ThrowsException<ArgumentNullException>(() => Program.SaveToJson(athletes, ""));
        Assert.ThrowsException<ArgumentNullException>(() => Program.ReadFromJson(null));
        Assert.ThrowsException<ArgumentNullException>(() => Program.AddLoaded(null, athletes, 10));
        Assert.ThrowsException<ArgumentNullException>(() => Program.ClearAll(null));
    }
}
