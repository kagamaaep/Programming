using System.Collections.ObjectModel;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model;

/// <summary>
/// Хранит данные обо всех товарах и покупателях магазина.
/// </summary>
public class Store : ICloneable, IEquatable<Store>
{
    private ObservableCollection<Item> _items;
    private ObservableCollection<Customer> _customers;

    /// <summary>
    /// Возвращает и задаёт список товаров.
    /// </summary>
    public ObservableCollection<Item> Items
    {
        get
        {
            return _items;
        }
        set
        {
            ValueValidator.AssertValueNotNull(value, nameof(Items));
            _items = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт список покупателей.
    /// </summary>
    public ObservableCollection<Customer> Customers
    {
        get
        {
            return _customers;
        }
        set
        {
            ValueValidator.AssertValueNotNull(value, nameof(Customers));
            _customers = value;
        }
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Store"/> с пустыми списками товаров и покупателей.
    /// </summary>
    public Store()
    {
        _items = new ObservableCollection<Item>();
        _customers = new ObservableCollection<Customer>();
    }

    /// <summary>
    /// Выполняет глубокое копирование магазина, включая все товары и всех покупателей.
    /// </summary>
    /// <returns>Независимая копия объекта <see cref="Store"/>.</returns>
    public object Clone()
    {
        var copy = new Store();
        foreach (var item in _items)
        {
            copy.Items.Add((Item)item.Clone());
        }

        foreach (var customer in _customers)
        {
            copy.Customers.Add((Customer)customer.Clone());
        }

        return copy;
    }

    /// <inheritdoc />
    public bool Equals(Store? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Items.SequenceEqual(other.Items)
            && Customers.SequenceEqual(other.Customers);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as Store);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in _items)
        {
            hash.Add(item);
        }

        foreach (var customer in _customers)
        {
            hash.Add(customer);
        }

        return hash.ToHashCode();
    }
}