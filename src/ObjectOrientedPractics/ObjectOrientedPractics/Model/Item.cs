using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model;

/// <summary>
/// Представляет модель товара с Id, именем, описанием и стоимостью.
/// </summary>
public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
{
    private readonly int _id;
    private string _name = string.Empty;
    private string _info = string.Empty;
    private double _cost;

    /// <summary>
    /// Возникает при изменении названия товара.
    /// </summary>
    public event EventHandler<EventArgs>? NameChanged;

    /// <summary>
    /// Возникает при изменении описания товара.
    /// </summary>
    public event EventHandler<EventArgs>? InfoChanged;

    /// <summary>
    /// Возникает при изменении стоимости товара.
    /// </summary>
    public event EventHandler<EventArgs>? CostChanged;

    /// <summary>
    /// Возвращает Id товара.
    /// </summary>
    public int Id { get { return _id; } }

    /// <summary>
    /// Возвращает и задаёт название товара.
    /// </summary>
    /// <exception cref="ArgumentException">Выбрасывается, если длина строки превышает 200 символов.</exception>
    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 200, nameof(Name));
            if (_name != value)
            {
                _name = value;
                NameChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задаёт информацию о товаре.
    /// </summary>
    /// <exception cref="ArgumentException">Выбрасывается, если длина строки превышает 1000 символов.</exception>
    public string Info
    {
        get
        {
            return _info;
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 1000, nameof(Info));
            if (_info != value)
            {
                _info = value;
                InfoChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задаёт стоимость товара.
    /// </summary>
    /// <exception cref="ArgumentException">Выбрасывается, если значение находится вне диапазона от 0 до 100 000.</exception>
    public double Cost
    {
        get
        {
            return _cost;
        }
        set
        {
            ValueValidator.AssertOnRange(value, 0, 100000, nameof(Cost));
            if (_cost != value)
            {
                _cost = value;
                CostChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Возвращает и задаёт категорию товара.
    /// </summary>
    public Category Category { get; set; }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Item"/> по умолчанию с автоматической генерацией идентификатора.
    /// </summary>
    public Item()
    {
        _id = IdGenerator.GetNextId();
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Item"/> с заданными параметрами.
    /// </summary>
    /// <param name="name">Название товара. Должно быть не более 200 символов.</param>
    /// <param name="info">Описание товара. Должно быть не более 1000 символов.</param>
    /// <param name="cost">Стоимость товара. Должна быть в диапазоне от 0 до 100 000.</param>
    /// <param name="category">Категория товара.</param>
    public Item(string name, string info, double cost, Category category)
    {
        Name = name;
        Info = info;
        Cost = cost;
        Category = category;
        _id = IdGenerator.GetNextId();
    }

    /// <summary>
    /// Возвращает строковое представление текущего товара для отображения в интерфейсе.
    /// </summary>
    /// <returns>Название товара.</returns>
    public override string ToString() { return Name; }

    /// <inheritdoc />
    public object Clone()
    {
        return new Item(Name, Info, Cost, Category);
    }

    /// <inheritdoc />
    public bool Equals(Item? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Name == other.Name
            && Info == other.Info
            && Cost.Equals(other.Cost)
            && Category == other.Category;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as Item);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Info, Cost, Category);
    }

    /// <inheritdoc />
    public int CompareTo(Item? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Cost.CompareTo(other.Cost);
    }
}
