# Lab-5. Модульне тестування (unit testing)

Модульне тестування класу `Athlete` з Lab-4 за допомогою фреймворку **MSTest**.

## Структура рішення

| Проект | Призначення |
|---|---|
| `SportApp` | основна програма з Lab-4 (клас `Athlete`, перелічення `SportType`) |
| `SportApp.Tests` | MSTest-проект, тест-клас `AthleteTests` |

## Тест-клас `AthleteTests`

- 63 тест-методи (110 тестів з урахуванням `[DataRow]`), кожен за шаблоном **AAA** (Arrange, Act, Assert);
- назви методів відображають суть тесту: `Метод_Умова_ОчікуванийРезультат`;
- атрибути: `[TestClass]`, `[TestMethod]`, `[DataRow(...)]`, `[ExpectedException(...)]`, `[TestInitialize]`, `[TestCleanup]`;
- методи `Assert`: `AreEqual`, `AreNotSame`, `AreSame`, `IsTrue`, `IsFalse`, `IsNull`, `IsNotNull`, `ThrowsException`,
  а також `StringAssert.Contains`;
- покрито всі конструктори, нестатичні й статичні методи, секції `set` властивостей, `Parse` / `TryParse` / `ToString`.

Покриття коду класу `Athlete`: **100 % рядків, 100 % розгалужень** (coverlet).

## Запуск

```bash
cd Lab-5
dotnet test
dotnet test --collect:"XPlat Code Coverage"   # з покриттям коду
```

Пакети: MSTest 3.6.4, Microsoft.NET.Test.Sdk 17.11.1, coverlet.collector 6.0.2.
