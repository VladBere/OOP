namespace ClubApp;

// Об'єкт, для якого діє знижка
public interface IDiscountable
{
    // Розмір знижки у відсотках (0..100)
    int GetDiscountPercent();
}
