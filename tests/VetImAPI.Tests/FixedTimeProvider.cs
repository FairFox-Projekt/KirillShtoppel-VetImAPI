namespace VetImAPI.Tests;

//Фиксированное время для тестов
public class FixedTimeProvider : TimeProvider
{
    public static readonly DateOnly Today = new(2026, 6, 15);

    public override DateTimeOffset GetUtcNow() =>
        new(Today.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
}
