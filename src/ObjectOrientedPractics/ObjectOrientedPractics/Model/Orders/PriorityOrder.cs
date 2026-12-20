using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model.Orders;

/// <summary>
/// Представляет заказ приоритетного обслуживания с выбором даты и времени доставки.
/// </summary>
public class PriorityOrder : Order
{
    /// <summary>
    /// Возвращает список допустимых диапазонов времени доставки.
    /// </summary>
    public static readonly string[] DeliveryTimeRanges =
    [
        "9:00 - 11:00",
        "11:00 - 13:00",
        "13:00 - 15:00",
        "15:00 - 17:00",
        "17:00 - 19:00",
        "19:00 - 21:00"
    ];

    private DateTime _deliveryDate;
    private string _deliveryTime;

    /// <summary>
    /// Возвращает и задает желаемую дату доставки.
    /// </summary>
    public DateTime DeliveryDate
    {
        get { return _deliveryDate; }
        set { _deliveryDate = value; }
    }

    /// <summary>
    /// Возвращает и задает желаемый диапазон времени доставки.
    /// </summary>
    public string DeliveryTime
    {
        get { return _deliveryTime; }
        set
        {
            ValueValidator.AssertValueNotNull(value, nameof(DeliveryTime));
            _deliveryTime = value;
        }
    }

    /// <summary>
    /// Создает пустой экземпляр класса <see cref="PriorityOrder"/>.
    /// </summary>
    [JsonConstructor]
    public PriorityOrder() : base()
    {
        DeliveryDate = DateTime.Today.AddDays(1);
        DeliveryTime = DeliveryTimeRanges[0];
    }

    /// <summary>
    /// Создает экземпляр класса <see cref="PriorityOrder"/> с заданными параметрами.
    /// </summary>
    /// <param name="address">Адрес доставки.</param>
    /// <param name="items">Список товаров.</param>
    /// <param name="deliveryDate">Желаемая дата доставки.</param>
    /// <param name="deliveryTime">Желаемое время доставки.</param>
    public PriorityOrder(Address address, ObservableCollection<Item> items, DateTime deliveryDate, string deliveryTime)
        : base(address, items)
    {
        DeliveryDate = deliveryDate;
        DeliveryTime = deliveryTime;
    }

    /// <inheritdoc />
    public override object Clone()
    {
        var clonedItems = new ObservableCollection<Item>();
        foreach (var item in Items)
        {
            clonedItems.Add((Item)item.Clone());
        }

        var copy = new PriorityOrder((Address)Address.Clone(), clonedItems, DeliveryDate, DeliveryTime)
        {
            DiscountAmount = DiscountAmount,
            Status = Status,
            StatusHistory = new Dictionary<DateTime, OrderStatus>(StatusHistory)
        };

        return copy;
    }

    /// <inheritdoc />
    public override bool Equals(Order? other)
    {
        if (other is not PriorityOrder priorityOther)
        {
            return false;
        }

        return base.Equals(other)
            && DeliveryDate == priorityOther.DeliveryDate
            && DeliveryTime == priorityOther.DeliveryTime;
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), DeliveryDate, DeliveryTime);
    }
}