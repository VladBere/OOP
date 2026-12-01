namespace ClubApp;

// Об'єкт, який можна забронювати (зайняти) і звільнити
public interface IBookable
{
    // true — вільний для бронювання
    bool IsAvailable { get; }

    // Зайняти; якщо вже зайнято — InvalidOperationException
    void Book();

    // Звільнити; якщо вже вільно — InvalidOperationException
    void Release();
}
