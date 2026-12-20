using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model.Orders;

/// <summary>
/// Представляет заказ покупателя с историей изменения статусов.
/// </summary>
[JsonDerivedType(typeof(Order), typeDiscriminator: "order")]
[JsonDerivedType(typeof(PriorityOrder), typeDiscriminator: "priorityOrder")]
public class Order : IEquatable<Order>, ICloneable
{
    private readonly int _id;
    private Address _address;
    private ObservableCollection<Item> _items;
    private OrderStatus _status;
    private Dictionary<DateTime, OrderStatus> _statusHistory;

    /// <summary>
    /// Возвращает уникальный идентификатор заказа.
    /// </summary>
    [JsonInclude]
    public int Id
    {
        get { return _id; }
        private init { _id = value; }
    }

    /// <summary>
    /// Возвращает дату и время последнего изменения статуса заказа.
    /// </summary>
    [JsonIgnore]
    public DateTime Date
    {
        get
        {
            if (_statusHistory != null && _statusHistory.Count > 0)
            {
                return _statusHistory.Keys.Max();
            }

            return DateTime.Now;
        }
    }

    /// <summary>
    /// Возвращает и задает историю изменения статусов заказа.
    /// </summary>
    public Dictionary<DateTime, OrderStatus> StatusHistory
    {
        get { return _statusHistory; }
        set
        {
            ValueValidator.AssertValueNotNull(value, nameof(StatusHistory));
            _statusHistory = value;
        }
    }

    /// <summary>
    /// Возвращает и задает адрес доставки заказа.
    /// </summary>
    public Address Address
    {
        get { return _address; }
        set
        {
            ValueValidator.AssertValueNotNull(value, nameof(Address));
            _address = value;
        }
    }

    /// <summary>
    /// Возвращает и задает список товаров в заказе.
    /// </summary>
    public ObservableCollection<Item> Items
    {
        get { return _items; }
        set
        {
            ValueValidator.AssertValueNotNull(value, nameof(Items));
            _items = value;
        }
    }

    /// <summary>
    /// Возвращает общую стоимость всех товаров в заказе.
    /// </summary>
    [JsonIgnore]
    public double Amount
    {
        get
        {
            if (_items == null || _items.Count == 0)
            {
                return 0.0;
            }

            double total = 0.0;
            foreach (var item in _items)
            {
                total += item.Cost;
            }

            return total;
        }
    }

    /// <summary>
    /// Возвращает и задает размер применённой к заказу скидки.
    /// </summary>
    public double DiscountAmount { get; set; }

    /// <summary>
    /// Возвращает итоговую стоимость заказа с учётом скидки.
    /// </summary>
    [JsonIgnore]
    public double Total
    {
        get { return Math.Max(0.0, Amount - DiscountAmount); }
    }

    /// <summary>
    /// Возвращает и задает текущий статус заказа с записью в историю изменений.
    /// </summary>
    public OrderStatus Status
    {
        get { return _status; }
        set
        {
            _status = value;
            if (_statusHistory == null)
            {
                _statusHistory = new Dictionary<DateTime, OrderStatus>();
            }

            DateTime timestamp = DateTime.Now;
            while (_statusHistory.ContainsKey(timestamp))
            {
                timestamp = timestamp.AddTicks(1);
            }

            _statusHistory[timestamp] = value;
        }
    }

    /// <summary>
    /// Создает пустой экземпляр класса <see cref="Order"/>.
    /// </summary>
    [JsonConstructor]
    public Order()
    {
        _id = IdGenerator.GetNextId();
        _address = new Address();
        _items = new ObservableCollection<Item>();
        _statusHistory = new Dictionary<DateTime, OrderStatus>();
        Status = OrderStatus.New;
    }

    /// <summary>
    /// Создает экземпляр класса <see cref="Order"/> с заданными параметрами.
    /// </summary>
    /// <param name="address">Адрес доставки.</param>
    /// <param name="items">Список товаров.</param>
    public Order(Address address, ObservableCollection<Item> items)
    {
        _id = IdGenerator.GetNextId();
        Address = address;
        Items = items;
        _statusHistory = new Dictionary<DateTime, OrderStatus>();
        Status = OrderStatus.New;
    }

    /// <inheritdoc />
    public virtual object Clone()
    {
        var clonedItems = new ObservableCollection<Item>();
        foreach (var item in _items)
        {
            clonedItems.Add((Item)item.Clone());
        }

        var copy = new Order((Address)Address.Clone(), clonedItems)
        {
            DiscountAmount = DiscountAmount,
            _status = _status,
            _statusHistory = new Dictionary<DateTime, OrderStatus>(_statusHistory)
        };

        return copy;
    }

    /// <inheritdoc />
    public virtual bool Equals(Order? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (GetType() != other.GetType())
        {
            return false;
        }

        return Address.Equals(other.Address)
            && Status == other.Status
            && DiscountAmount.Equals(other.DiscountAmount)
            && Items.SequenceEqual(other.Items);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as Order);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(GetType());
        hash.Add(Address);
        hash.Add(Status);
        hash.Add(DiscountAmount);
        foreach (var item in Items)
        {
            hash.Add(item);
        }

        return hash.ToHashCode();
    }
}