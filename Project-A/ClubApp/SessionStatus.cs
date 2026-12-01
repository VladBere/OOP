namespace ClubApp;

// Стан ігрового сеансу
public enum SessionStatus
{
    Active,     // сеанс триває
    Finished,   // сеанс завершено
    Cancelled   // сеанс скасовано (кошти повернуто клієнту)
}
