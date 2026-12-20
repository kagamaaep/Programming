using System.Text.Json.Serialization;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Model.Discounts;

/// <summary>
/// Представляет процентную скидку на конкретную категорию товаров (от 1% до 10%).
/// </summary>
public class PercentDiscount : IDiscount, IComparable<PercentDiscount>, IEquatable<PercentDiscount>
{
    private const int MinDiscount = 1;
    private const int MaxDiscount = 10;
    private const double StepAmount = 1000.0;

    private int _currentDiscount = MinDiscount;
    private double _totalSpent;

    /// <summary>
    /// Возвращает и задает категорию товаров, на которую предоставляется скидка.
    /// </summary>
    public Category Category { get; set; }

    /// <summary>
    /// Возвращает текущий процент скидки (от 1 до 10).
    /// </summary>
    [JsonInclude]
    public int CurrentDiscount
    {
        get { return _currentDiscount; }
        private set
        {
            if (value < MinDiscount || value > MaxDiscount)
            {
                throw new ArgumentException(
                    $"Скидка должна быть в диапазоне от {MinDiscount} до {MaxDiscount}%.",
                    nameof(CurrentDiscount));
            }

            _currentDiscount = value;
        }
    }

    /// <summary>
    /// Возвращает общую сумму покупок в данной категории.
    /// </summary>
    [JsonInclude]
    public double TotalSpent
    {
        get { return _totalSpent; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Сумма покупок не может быть отрицательной.", nameof(TotalSpent));
            }

            _totalSpent = value;
        }
    }

    /// <inheritdoc />
    [JsonIgnore]
    public string Info => $"Процентная \"{Category}\" - {CurrentDiscount}%";

    /// <summary>
    /// Создает экземпляр класса <see cref="PercentDiscount"/> для указанной категории товаров.
    /// </summary>
    /// <param name="category">Категория товаров.</param>
    [JsonConstructor]
    public PercentDiscount(Category category)
    {
        Category = category;
        CurrentDiscount = MinDiscount;
        TotalSpent = 0.0;
    }

    /// <inheritdoc />
    public double Calculate(List<Item> items)
    {
        if (items == null || items.Count == 0)
        {
            return 0.0;
        }

        double categoryTotal = CalculateCategoryTotal(items);
        return categoryTotal * (CurrentDiscount / 100.0);
    }

    /// <inheritdoc />
    public double Apply(List<Item> items)
    {
        return Calculate(items);
    }

    /// <inheritdoc />
    public void Update(List<Item> items)
    {
        if (items == null || items.Count == 0)
        {
            return;
        }

        TotalSpent += CalculateCategoryTotal(items);
        int calculatedDiscount = MinDiscount + (int)(TotalSpent / StepAmount);
        CurrentDiscount = Math.Min(MaxDiscount, calculatedDiscount);
    }

    /// <inheritdoc />
    public object Clone()
    {
        return new PercentDiscount(Category)
        {
            CurrentDiscount = CurrentDiscount,
            TotalSpent = TotalSpent
        };
    }

    /// <inheritdoc />
    public int CompareTo(PercentDiscount? other)
    {
        if (other is null)
        {
            return 1;
        }

        return CurrentDiscount.CompareTo(other.CurrentDiscount);
    }

    /// <inheritdoc />
    public bool Equals(PercentDiscount? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Category == other.Category
            && CurrentDiscount == other.CurrentDiscount
            && TotalSpent.Equals(other.TotalSpent);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as PercentDiscount);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(Category, CurrentDiscount, TotalSpent);
    }

    private double CalculateCategoryTotal(List<Item> items)
    {
        double total = 0.0;
        foreach (var item in items)
        {
            if (item.Category == Category)
            {
                total += item.Cost;
            }
        }

        return total;
    }
}