# Lab-4. Статичні поля, властивості, методи

Продовження Lab-3 (предметна область — спорт, клас `Athlete`).

## Що змінено порівняно з Lab-3

**Статичні поля та властивості:**

| Член класу | Призначення |
|---|---|
| `private static int counter` + `public static int Counter { get; }` | лічильник коректно створених об'єктів (збільшується в кінці конструктора) |
| `private static int minAge` + `public static int MinAge { get; set; }` | мінімальний вік для реєстрації в клубі (5..18), впливає на перевірку `BirthDate` |
| `static Athlete()` | статичний конструктор: ініціалізує `counter = 0`, `MinAge = 10` |

**Статичні методи:**

- `Athlete.Parse(string s)` — перетворює рядок `Name;dd.MM.yyyy;Sport;Weight;Medals;IsProfessional;Country`
  на об'єкт; при помилках генерує `ArgumentNullException`, `FormatException`, `ArgumentException`.
- `Athlete.TryParse(string s, out Athlete obj)` — викликає `Parse`, замість exception повертає `false`.
- `Athlete.IsOlympicCandidate(Athlete)` — чи є спортсмен кандидатом до олімпійської збірної.
- `Athlete.GetStronger(Athlete, Athlete)` — сильніший зі спортсменів за рейтингом.
- `Athlete.ValidateName / ValidateBirthDate / ValidateSport / ValidateWeight / ValidateMedals` —
  перевірки, які використовують і властивості, і основна програма.

**`public override string ToString()`** — повертає рядок у форматі, який підтримують `Parse` і `TryParse`.

**Меню програми:**

```
1 - Add athlete              (+ новий режим: введення рядка і перетворення через TryParse)
2 - Show all athletes        (+ виведення Athlete.Counter)
3 - Find athlete
4 - Demonstrate behavior
5 - Delete athlete
6 - Demonstrate static methods   (новий пункт)
0 - Exit
```

## Запуск

```bash
cd Lab-4
dotnet run --project SportApp
```
