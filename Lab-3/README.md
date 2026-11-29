# Lab-3. Конструктори, перевантаження (overloading)

Продовження Lab-2 (предметна область — спорт, клас `Athlete`).

## Що змінено порівняно з Lab-2

**Конструктори класу `Athlete`:**

| Конструктор | Призначення |
|---|---|
| `Athlete()` | значення за замовчуванням; використовується з ініціалізатором об'єкта `new Athlete { Name = ..., ... }` |
| `Athlete(name, sport)` | викликає `Athlete(name, birthDate, sport)` через `: this(...)` |
| `Athlete(name, birthDate, sport)` | викликає повний конструктор через `: this(...)` |
| `Athlete(name, birthDate, sport, weight, medals, isProfessional)` | повний конструктор, перевірки — через властивості |

**Перевантажені методи:**

- `Train()`, `Train(int hours)`, `Train(int hours, int intensity)`
- `Rest()`, `Rest(int hours)`
- `Compete(int opponentRating)`, `Compete(Athlete opponent)`

**Програма:** при додаванні (вручну чи автоматично) об'єкт створюється випадково обраним конструктором,
користувач бачить, який саме конструктор спрацював. Якщо значення не пройшло перевірку у властивості,
програма просить повторно ввести саме це значення (`ArgumentException.ParamName`).
У пункті «Demonstrate behavior» продемонстровано всі перевантажені методи.

## Запуск

```bash
cd Lab-3
dotnet run --project SportApp
```
