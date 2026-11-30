# Lab-7. Serialization / Deserialization

Продовження Lab-6: збереження колекції `List<Athlete>` у файли `*.csv` і `*.json` та зчитування з них.

## CSV (поелементно)

- `SaveToCsv(list, path)` — заголовок `Name;BirthDate;Sport;Weight;Medals;IsProfessional;Country` + рядок `ToString()` для кожного об'єкта.
- `ReadFromCsv(path, out skipped)` — кожен рядок перетворюється `Athlete.TryParse`; до колекції потрапляють
  лише коректні об'єкти, «биті» рядки (пропущені дані, неправильні типи) пропускаються.

## JSON (уся колекція одразу, Newtonsoft.Json)

- `SaveToJson(list, path)` / `ReadFromJson(path)`.
- Серіалізуються лише головні властивості (`[JsonObject(MemberSerialization.OptIn)]`), їх перейменовано:
  `full_name`, `date_of_birth`, `discipline` (рядком), `weight_kg`, `medals_count`, `is_pro`.
- Лічильник `Athlete.Counter` збільшується лише для успішно десеріалізованих об'єктів (`[OnDeserialized]`).

## Меню (нові пункти)

```
7 - Save collection to file    (1 - *.csv, 2 - *.json)
8 - Load collection from file  (1 - *.csv, 2 - *.json) — об'єкти додаються до наявних
9 - Clear collection           (List.Clear + Athlete.ResetCounter)
```

Тест-клас `SerializationTests` + тести з Lab-6: 169 тестів, усі пройдено.

## Запуск

```bash
cd Lab-7
dotnet run --project SportApp
dotnet test
```

Пакети: Newtonsoft.Json 13.0.3, MSTest 3.6.4, Microsoft.NET.Test.Sdk 17.11.1, coverlet.collector 6.0.2.
