using System.ComponentModel;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;

namespace ObjectOrientedPractics.View.Controls;

/// <summary>
/// Предоставляет элемент управления для отображения информации о выбранном заказе и изменения его статуса и времени доставки.
/// </summary>
public partial class OrderControl : UserControl
{
    private Order? _selectedOrder;
    private PriorityOrder? _selectedPriorityOrder;

    /// <summary>
    /// Событие, возникающее при изменении статуса заказа пользователем.
    /// </summary>
    public event EventHandler? StatusChanged;

    /// <summary>
    /// Возвращает и задает отображаемый заказ.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Order? Order
    {
        get { return _selectedOrder; }
        set
        {
            _selectedOrder = value;

            if (_selectedOrder is PriorityOrder priorityOrder)
            {
                _selectedPriorityOrder = priorityOrder;
            }
            else
            {
                _selectedPriorityOrder = null;
            }

            UpdateOrderInfo();
        }
    }

    public OrderControl()
    {
        InitializeComponent();

        IdTextBox.ReadOnly = true;
        CreatedTextBox.ReadOnly = true;
        OrderItemsListBox.SelectionMode = SelectionMode.None;

        foreach (var status in Enum.GetValues(typeof(OrderStatus)))
        {
            StatusComboBox.Items.Add(status);
        }

        DeliveryTimeComboBox.Items.AddRange(PriorityOrder.DeliveryTimeRanges);
        PriorityOptionsPanel.Visible = false;

        UpdateOrderInfo();
    }

    private void UpdateOrderInfo()
    {
        if (_selectedOrder == null)
        {
            IdTextBox.Text = string.Empty;
            CreatedTextBox.Text = string.Empty;
            StatusComboBox.SelectedIndex = -1;
            StatusComboBox.Enabled = false;
            PriorityOptionsPanel.Visible = false;
            DeliveryTimeComboBox.SelectedIndex = -1;
            addressControl1.Address = new Address();
            OrderItemsListBox.Items.Clear();
            AmountValueLabel.Text = "0.00";
            TotalValueLabel.Text = "0.00";
            return;
        }

        IdTextBox.Text = _selectedOrder.Id.ToString();
        CreatedTextBox.Text = _selectedOrder.Date.ToString();
        StatusComboBox.Enabled = true;
        StatusComboBox.SelectedItem = _selectedOrder.Status;
        addressControl1.Address = _selectedOrder.Address;

        if (_selectedPriorityOrder != null)
        {
            PriorityOptionsPanel.Visible = true;
            DeliveryTimeComboBox.SelectedItem = _selectedPriorityOrder.DeliveryTime;
        }
        else
        {
            PriorityOptionsPanel.Visible = false;
            DeliveryTimeComboBox.SelectedIndex = -1;
        }

        OrderItemsListBox.Items.Clear();
        foreach (var item in _selectedOrder.Items)
        {
            OrderItemsListBox.Items.Add(item);
        }

        AmountValueLabel.Text = _selectedOrder.Amount.ToString("F2");
        TotalValueLabel.Text = _selectedOrder.Total.ToString("F2");
    }

    private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_selectedOrder == null || StatusComboBox.SelectedItem is not OrderStatus newStatus)
        {
            return;
        }

        if (_selectedOrder.Status != newStatus)
        {
            _selectedOrder.Status = newStatus;
            CreatedTextBox.Text = _selectedOrder.Date.ToString();
            StatusChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_selectedPriorityOrder == null || DeliveryTimeComboBox.SelectedItem is not string newTime)
        {
            return;
        }

        _selectedPriorityOrder.DeliveryTime = newTime;
    }
}
