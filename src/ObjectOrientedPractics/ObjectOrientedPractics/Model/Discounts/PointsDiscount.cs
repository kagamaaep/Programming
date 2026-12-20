using System.Text.Json.Serialization;

namespace ObjectOrientedPractics.Model.Discounts;

/// <summary>
/// Представляет накопительную скидку в баллах (1 балл = 1 рубль скидки).
/// </summary>
public class PointsDiscount : IDiscount, IComparable<PointsDiscount>, IEquatable<PointsDiscount>
{
    private int _points;

    /// <summary>
    /// Возвращает количество накопленных баллов.
    /// </summary>
    [JsonInclude]
    public int Points
    {
        get { return _points; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Количество баллов не может быть отрицательным.", nameof(Points));
            }

            _points = value;
        }
    }

    /// <inheritdoc />
    [JsonIgnore]
    public string Info => $"Накопительная - {Points} баллов";

    /// <summary>
    /// Создает экземпляр класса <see cref="PointsDiscount"/> с нулевым балансом баллов.
    /// </summary>
    [JsonConstructor]
    public PointsDiscount()
    {
        Points = 0;
    }

    /// <summary>
    /// Создает экземпляр класса <see cref="PointsDiscount"/> с заданным количеством баллов.
    /// </summary>
    /// <param name="points">Начальное количество баллов.</param>
    public PointsDiscount(int points)
    {
        Points = points;
    }

    /// <inheritdoc />
    public double Calculate(List<Item> items)
    {
        if (items == null || items.Count == 0 || Points == 0)
        {
            return 0.0;
        }

        double total = CalculateTotal(items);
        int maxDiscount = (int)(total * 0.3);

        return Math.Min(Points, maxDiscount);
    }

    /// <inheritdoc />
    public double Apply(List<Item> items)
    {
        double discount = Calculate(items);
        Points -= (int)discount;
        return discount;
    }

    /// <inheritdoc />
    public void Update(List<Item> items)
    {
        if (items == null || items.Count == 0)
        {
            return;
        }

        double total = CalculateTotal(items);
        int earnedPoints = (int)Math.Ceiling(total * 0.1);
        Points += earnedPoints;
    }

    /// <inheritdoc />
    public object Clone()
    {
        return new PointsDiscount(Points);
    }

    /// <inheritdoc />
    public int CompareTo(PointsDiscount? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Points.CompareTo(other.Points);
    }

    /// <inheritdoc />
    public bool Equals(PointsDiscount? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Points == other.Points;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as PointsDiscount);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return Points.GetHashCode();
    }

    private static double CalculateTotal(List<Item> items)
    {
        double total = 0.0;
        foreach (var item in items)
        {
            total += item.Cost;
        }

        return total;
    }
}