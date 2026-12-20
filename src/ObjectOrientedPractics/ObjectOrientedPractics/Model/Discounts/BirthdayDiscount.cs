using System.Text.Json.Serialization;

namespace ObjectOrientedPractics.Model.Discounts;

/// <summary>
/// Представляет скидку по дню рождения (10% на все товары в течение недели до и после дня рождения).
/// </summary>
public class BirthdayDiscount : IDiscount, IEquatable<BirthdayDiscount>
{
    private const int DiscountPercent = 10;
    private const int DaysWindow = 7;

    /// <summary>
    /// Возвращает и задает дату рождения покупателя (передается по значению).
    /// </summary>
    [JsonInclude]
    public DateTime Birthday { get; set; }

    /// <inheritdoc />
    [JsonIgnore]
    public string Info =>
        $"День рождения ({Birthday:dd.MM}) - {DiscountPercent}%" +
        (IsBirthdayPeriod(DateTime.Today) ? " (активна)" : "");

    /// <summary>
    /// Создает экземпляр класса <see cref="BirthdayDiscount"/> с указанной датой рождения.
    /// </summary>
    /// <param name="birthday">Дата рождения покупателя.</param>
    [JsonConstructor]
    public BirthdayDiscount(DateTime birthday)
    {
        Birthday = birthday.Date;
    }

    /// <inheritdoc />
    public double Calculate(List<Item> items)
    {
        if (items == null || items.Count == 0 || !IsBirthdayPeriod(DateTime.Today))
        {
            return 0.0;
        }

        double total = 0.0;
        foreach (var item in items)
        {
            total += item.Cost;
        }

        return total * (DiscountPercent / 100.0);
    }

    /// <inheritdoc />
    public double Apply(List<Item> items)
    {
        return Calculate(items);
    }

    /// <inheritdoc />
    public void Update(List<Item> items)
    {
        // Скидка по дню рождения не накапливается и не расходуется.
    }

    /// <inheritdoc />
    public object Clone()
    {
        return new BirthdayDiscount(Birthday);
    }

    /// <inheritdoc />
    public bool Equals(BirthdayDiscount? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Birthday == other.Birthday;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as BirthdayDiscount);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return Birthday.GetHashCode();
    }

    /// <summary>
    /// Проверяет, попадает ли указанная дата в интервал одной недели до или после дня рождения.
    /// </summary>
    /// <param name="currentDate">Проверяемая дата.</param>
    /// <returns><c>true</c>, если скидка действует в эту дату; иначе <c>false</c>.</returns>
    public bool IsBirthdayPeriod(DateTime currentDate)
    {
        DateTime today = currentDate.Date;

        for (int yearOffset = -1; yearOffset <= 1; yearOffset++)
        {
            int targetYear = today.Year + yearOffset;
            int maxDayInMonth = DateTime.DaysInMonth(targetYear, Birthday.Month);
            int day = Math.Min(Birthday.Day, maxDayInMonth);
            DateTime birthdayInYear = new DateTime(targetYear, Birthday.Month, day);

            if (Math.Abs((today - birthdayInYear).TotalDays) <= DaysWindow)
            {
                return true;
            }
        }

        return false;
    }
}