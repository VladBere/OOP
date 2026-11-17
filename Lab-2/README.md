# Lab-2. Інкапсуляція, властивості

Продовження Lab-1 (предметна область — спорт, клас `Athlete`).

## Що змінено порівняно з Lab-1

- Усі поля класу `Athlete` закриті (`private`).
- Для полів додано `public`-властивості `Name`, `BirthDate`, `Sport`, `Weight`, `Medals`, `IsProfessional`;
  у секціях `set` виконуються перевірки, при некоректному значенні генерується exception
  (`ArgumentNullException`, `ArgumentException`, `ArgumentOutOfRangeException`) з інформативним повідомленням.
- Автовластивість зі значенням за замовчуванням: `Country = "Ukraine"`.
- Обчислювальні властивості: `Age`, `Category` (Junior / Senior / Veteran), `Rating`.
- Властивості з різним рівнем доступу: `Energy { get; private set; }`, `TrainingHours { get; private set; }`.
- Закриті методи, що приховують деталі реалізації: `IsLatinName`, `CheckHours`, `CalculateTrainingCost`, `ChangeEnergy`.
- `Program.cs` більше не перевіряє обмеження — лише присвоює значення властивостям і обробляє exceptions.

Меню не змінилося: 1 – Add, 2 – Show all, 3 – Find, 4 – Demonstrate behavior, 5 – Delete, 0 – Exit.

## Запуск

```bash
cd Lab-2
dotnet run --project SportApp
```
