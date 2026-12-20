using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model;

/// <summary>
/// Представляет покупателя магазина с уникальным идентификатором, именем, адресом, корзиной, списком заказов и скидок.
/// </summary>
public class Customer : ICloneable, IEquatable<Customer>
{
    private readonly int _id;
    private string _fullName;
    private Address _address;
    private Cart _cart;
    private ObservableCollection<Order> _orders;
    private List<IDiscount> _discounts;
    private bool _isPriority;
    private DateTime _birthday = new DateTime(2000, 1, 1);

    /// <summary>
    /// Возвращает уникальный идентификатор покупателя.
    /// </summary>
    [JsonInclude]
    public int Id
    {
        get { return _id; }
        private init { _id = value; }
    }

    /// <summary>
    /// Возвращает и задает полное имя покупателя (не более 200 символов).
    /// </summary>
    public string FullName
    {
        get { return _fullName; }
        set
        {
            ValueValidator.AssertStringOnLength(value, 200, nameof(FullName));
            _fullName = value;
        }
    }

    /// <summary>
    /// Возвращает и задает адрес доставки покупателя.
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
    /// Возвращает и задает корзину покупателя.
    /// </summary>
    public Cart Cart
    {
        get { return _cart; }
        set { _cart = value; }
    }

    /// <summary>
    /// Возвращает и задает список заказов покупателя.
    /// </summary>
    public ObservableCollection<Order> Orders
    {
        get { return _orders; }
        set { _orders = value; }
    }

    /// <summary>
    /// Возвращает и задает список скидок покупателя.
    /// </summary>
    public List<IDiscount> Discounts
    {
        get { return _discounts; }
        set
        {
            ValueValidator.AssertValueNotNull(value, nameof(Discounts));
            _discounts = value;
        }
    }

    /// <summary>
    /// Возвращает и задает дату рождения покупателя.
    /// </summary>
    public DateTime Birthday
    {
        get { return _birthday; }
        set
        {
            _birthday = value.Date;

            if (_discounts != null)
            {
                foreach (var discount in _discounts)
                {
                    if (discount is BirthdayDiscount birthdayDiscount)
                    {
                        birthdayDiscount.Birthday = _birthday;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Возвращает и задает признак приоритетного покупателя.
    /// </summary>
    public bool IsPriority
    {
        get { return _isPriority; }
        set { _isPriority = value; }
    }

    /// <summary>
    /// Создает экземпляр класса <see cref="Customer"/> по умолчанию.
    /// </summary>
    [JsonConstructor]
    public Customer()
    {
        _id = IdGenerator.GetNextId();
        _fullName = "Покупатель";
        _address = new Address();
        _cart = new Cart();
        _orders = new ObservableCollection<Order>();
        _discounts = new List<IDiscount> { new PointsDiscount(), new BirthdayDiscount(_birthday) };
    }

    /// <summary>
    /// Создает экземпляр класса <see cref="Customer"/> с указанным полным именем и адресом.
    /// </summary>
    /// <param name="fullName">Полное имя покупателя.</param>
    /// <param name="address">Адрес доставки.</param>
    public Customer(string fullName, Address address)
    {
        _id = IdGenerator.GetNextId();
        FullName = fullName;
        Address = address;
        _cart = new Cart();
        _orders = new ObservableCollection<Order>();
        _discounts = new List<IDiscount> { new PointsDiscount(), new BirthdayDiscount(_birthday) };
    }

    /// <summary>
    /// Возвращает строковое представление покупателя для отображения в элементах интерфейса.
    /// </summary>
    /// <returns>Полное имя покупателя.</returns>
    public override string ToString()
    {
        return FullName;
    }

    /// <summary>
    /// Выполняет глубокое копирование покупателя, включая адрес, корзину, заказы (вместе с товарами) и скидки.
    /// </summary>
    /// <returns>Независимая копия объекта <see cref="Customer"/>.</returns>
    public object Clone()
    {
        var copy = new Customer(FullName, (Address)Address.Clone())
        {
            Cart = (Cart)Cart.Clone(),
            IsPriority = IsPriority,
            _birthday = _birthday
        };

        var clonedOrders = new ObservableCollection<Order>();
        foreach (var order in Orders)
        {
            clonedOrders.Add((Order)order.Clone());
        }
        copy.Orders = clonedOrders;

        var clonedDiscounts = new List<IDiscount>(Discounts.Count);
        foreach (var discount in Discounts)
        {
            clonedDiscounts.Add((IDiscount)discount.Clone());
        }
        copy.Discounts = clonedDiscounts;

        return copy;
    }

    /// <inheritdoc />
    public bool Equals(Customer? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return FullName == other.FullName
            && Address.Equals(other.Address)
            && IsPriority == other.IsPriority
            && Birthday == other.Birthday
            && Cart.Items.SequenceEqual(other.Cart.Items)
            && Orders.SequenceEqual(other.Orders)
            && Discounts.SequenceEqual(other.Discounts);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as Customer);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(FullName);
        hash.Add(Address);
        hash.Add(IsPriority);
        hash.Add(Birthday);
        foreach (var item in Cart.Items)
        {
            hash.Add(item);
        }
        foreach (var order in Orders)
        {
            hash.Add(order);
        }
        foreach (var discount in Discounts)
        {
            hash.Add(discount);
        }

        return hash.ToHashCode();
    }
}