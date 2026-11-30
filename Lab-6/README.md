# Lab-6. Generics. Collections

Продовження Lab-5 (предметна область — спорт, клас `Athlete`).

## Що змінено

- Усі об'єкти зберігаються в колекції `List<Athlete>` (замість масиву).
- `Program` — тепер звичайний `public static class` з методом `Main`.
- Додавання, пошук і видалення реалізовано через методи `List<T>` в окремих `public static` методах,
  які **не залежать від введення/виведення** (`Console`):

| Метод | Метод `List<T>` |
|---|---|
| `AddAthlete(list, athlete, maxCount)` | `Add` (з перевіркою ліміту N) |
| `FindByName(list, namePart)` | `FindAll` |
| `FindBySport(list, sport)` | `FindAll` |
| `GetByNumber(list, number)` | індексатор |
| `GetNumber(list, athlete)` | `IndexOf` |
| `RemoveByNumber(list, number)` | `RemoveAt` |
| `RemoveBySport(list, sport)` | `RemoveAll` |

- До тест-проекту додано тест-клас `ProgramTests` (тести методів вище); тести `AthleteTests` з Lab-5 збережено.
  Усього 140 тестів, усі пройдено.

## Запуск

```bash
cd Lab-6
dotnet run --project SportApp
dotnet test
```
