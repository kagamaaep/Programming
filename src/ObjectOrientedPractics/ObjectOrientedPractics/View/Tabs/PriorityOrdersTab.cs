using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.View.Tabs;

/// <summary>
/// Предоставляет вкладку для тестирования работы с единичным приоритетным заказом.
/// </summary>
public partial class PriorityOrdersTab : UserControl
{
    private PriorityOrder _order;

    public PriorityOrdersTab()
    {
        InitializeComponent();

        IdTextBox.ReadOnly = true;
        CreatedTextBox.ReadOnly = true;

        foreach (var status in Enum.GetValues(typeof(OrderStatus)))
        {
            StatusComboBox.Items.Add(status);
        }

        DeliveryTimeComboBox.Items.AddRange(PriorityOrder.DeliveryTimeRanges);

        _order = new PriorityOrder();
        UpdateOrderInfo();
    }

    /// <summary>
    /// Обновляет все элементы управления данными текущего приоритетного заказа.
    /// </summary>
    private void UpdateOrderInfo()
    {
        IdTextBox.Text = _order.Id.ToString();
        CreatedTextBox.Text = _order.Date.ToString();
        StatusComboBox.SelectedItem = _order.Status;
        DeliveryTimeComboBox.SelectedItem = _order.DeliveryTime;
        addressControl1.Address = _order.Address;

        OrderItemsListBox.Items.Clear();
        foreach (var item in _order.Items)
        {
            OrderItemsListBox.Items.Add(item);
        }

        AmountValueLabel.Text = _order.Amount.ToString("F2");
    }

    private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_order == null || StatusComboBox.SelectedItem is not OrderStatus newStatus)
        {
            return;
        }

        if (_order.Status != newStatus)
        {
            _order.Status = newStatus;
            CreatedTextBox.Text = _order.Date.ToString();
        }
    }

    private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_order == null || DeliveryTimeComboBox.SelectedItem is not string newTime)
        {
            return;
        }

        _order.DeliveryTime = newTime;
    }

    private void AddItemButton_Click(object sender, EventArgs e)
    {
        Item newItem = ItemFactory.GenerateItem();
        _order.Items.Add(newItem);
        OrderItemsListBox.Items.Add(newItem);
        AmountValueLabel.Text = _order.Amount.ToString("F2");
    }

    private void RemoveItemButton_Click(object sender, EventArgs e)
    {
        int selectedIndex = OrderItemsListBox.SelectedIndex;
        if (selectedIndex == -1)
        {
            return;
        }

        _order.Items.RemoveAt(selectedIndex);
        OrderItemsListBox.Items.RemoveAt(selectedIndex);

        if (OrderItemsListBox.Items.Count > 0)
        {
            OrderItemsListBox.SelectedIndex = selectedIndex < OrderItemsListBox.Items.Count
                ? selectedIndex
                : OrderItemsListBox.Items.Count - 1;
        }

        AmountValueLabel.Text = _order.Amount.ToString("F2");
    }

    private void ClearOrderButton_Click(object sender, EventArgs e)
    {
        _order = new PriorityOrder();
        UpdateOrderInfo();
    }
}