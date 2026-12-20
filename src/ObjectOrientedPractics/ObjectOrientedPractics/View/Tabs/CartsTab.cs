using System.Collections.ObjectModel;
using System.ComponentModel;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;

namespace ObjectOrientedPractics.View.Tabs;

/// <summary>
/// Представляет вкладку для управления корзиной покупателя и оформления заказов со скидками.
/// </summary>
public partial class CartsTab : UserControl
{
    private ObservableCollection<Item> _items;
    private ObservableCollection<Customer> _customers;

    /// <summary>
    /// Возвращает и задает список товаров магазина.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ObservableCollection<Item> Items
    {
        get
        {
            return _items;
        }
        set
        {
            _items = value;
            UpdateItemsListBox();
        }
    }

    /// <summary>
    /// Возвращает и задает список покупателей магазина.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ObservableCollection<Customer> Customers
    {
        get
        {
            return _customers;
        }
        set
        {
            _customers = value;
            UpdateCustomersComboBox();
        }
    }

    /// <summary>
    /// Возвращает и задает текущего выбранного покупателя.
    /// </summary>
    private Customer CurrentCustomer { get; set; }

    public CartsTab()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Обновляет данные на вкладке при переключении на нее.
    /// </summary>
    public void RefreshData()
    {
        UpdateItemsListBox();

        var selectedCustomer = CurrentCustomer;
        UpdateCustomersComboBox();

        if (selectedCustomer != null && _customers != null && _customers.Contains(selectedCustomer))
        {
            CustomerComboBox.SelectedItem = selectedCustomer;
        }
        else
        {
            CustomerComboBox.SelectedIndex = -1;
            CurrentCustomer = null;
            UpdateDiscountsCheckedListBox();
            UpdateCartTextBox();
        }
    }

    /// <summary>
    /// Обновляет список товаров в левом ListBox.
    /// </summary>
    private void UpdateItemsListBox()
    {
        ItemsListBox.Items.Clear();
        if (_items == null) return;

        foreach (var item in _items)
        {
            ItemsListBox.Items.Add(item);
        }
    }

    /// <summary>
    /// Обновляет список покупателей в ComboBox.
    /// </summary>
    private void UpdateCustomersComboBox()
    {
        CustomerComboBox.Items.Clear();
        if (_customers == null) return;

        foreach (var customer in _customers)
        {
            CustomerComboBox.Items.Add(customer);
        }
    }

    /// <summary>
    /// Обновляет список скидок выбранного покупателя и включает все галочки по умолчанию.
    /// </summary>
    private void UpdateDiscountsCheckedListBox()
    {
        DiscountsCheckedListBox.ItemCheck -= DiscountsCheckedListBox_ItemCheck;
        DiscountsCheckedListBox.Items.Clear();

        if (CurrentCustomer != null && CurrentCustomer.Discounts != null)
        {
            foreach (IDiscount discount in CurrentCustomer.Discounts)
            {
                DiscountsCheckedListBox.Items.Add(discount.Info, true);
            }
        }

        DiscountsCheckedListBox.ItemCheck += DiscountsCheckedListBox_ItemCheck;
    }

    /// <summary>
    /// Обновляет список товаров в корзине текущего покупателя и итоговые суммы с учетом скидок.
    /// </summary>
    private void UpdateCartTextBox()
    {
        CartTextBox.Clear();

        if (CurrentCustomer == null || CurrentCustomer.Cart == null)
        {
            AmountValueLabel.Text = "0.00";
            DiscountAmountValueLabel.Text = "0.00";
            TotalValueLabel.Text = "0.00";
            return;
        }

        CartTextBox.Lines = CurrentCustomer.Cart.Items.Select(item => item.ToString()).ToArray();
        double amount = CurrentCustomer.Cart.Amount;
        AmountValueLabel.Text = amount.ToString("F2");

        UpdateDiscountsAmount();
    }

    /// <summary>
    /// Пересчитывает размер доступной скидки и итоговую стоимость заказа на основе отмеченных скидок.
    /// </summary>
    private void UpdateDiscountsAmount()
    {
        if (CurrentCustomer == null || CurrentCustomer.Cart == null)
        {
            DiscountAmountValueLabel.Text = "0.00";
            TotalValueLabel.Text = "0.00";
            return;
        }

        double discountAmount = 0.0;
        var items = CurrentCustomer.Cart.Items.ToList();

        if (CurrentCustomer.Discounts != null)
        {
            for (int i = 0; i < CurrentCustomer.Discounts.Count && i < DiscountsCheckedListBox.Items.Count; i++)
            {
                if (DiscountsCheckedListBox.GetItemChecked(i))
                {
                    IDiscount discount = CurrentCustomer.Discounts[i];
                    discountAmount += discount.Calculate(items);
                }
            }
        }

        double amount = CurrentCustomer.Cart.Amount;
        double total = Math.Max(0.0, amount - discountAmount);

        DiscountAmountValueLabel.Text = discountAmount.ToString("F2");
        TotalValueLabel.Text = total.ToString("F2");
    }

    private void CustomerComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        CurrentCustomer = CustomerComboBox.SelectedItem as Customer;
        UpdateDiscountsCheckedListBox();
        UpdateCartTextBox();
    }

    private void DiscountsCheckedListBox_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        // Пересчет выполняется после фактического обновления состояния флажка.
        if (IsHandleCreated)
        {
            BeginInvoke(new Action(UpdateDiscountsAmount));
        }
    }

    private void AddToCartButton_Click(object sender, EventArgs e)
    {
        if (CurrentCustomer == null || ItemsListBox.SelectedItem is not Item selectedItem)
        {
            return;
        }

        CurrentCustomer.Cart.Items.Add(selectedItem);
        UpdateCartTextBox();
    }

    private void RemoveItemButton_Click(object sender, EventArgs e)
    {
        if (CurrentCustomer == null || CurrentCustomer.Cart.Items.Count == 0)
        {
            return;
        }

        int lineIndex = CartTextBox.GetLineFromCharIndex(CartTextBox.SelectionStart);
        if (lineIndex >= 0 && lineIndex < CurrentCustomer.Cart.Items.Count)
        {
            CurrentCustomer.Cart.Items.RemoveAt(lineIndex);
        }
        else
        {
            CurrentCustomer.Cart.Items.RemoveAt(CurrentCustomer.Cart.Items.Count - 1);
        }

        UpdateCartTextBox();
    }

    private void ClearCartButton_Click(object sender, EventArgs e)
    {
        if (CurrentCustomer == null)
        {
            return;
        }

        CurrentCustomer.Cart.Items.Clear();
        UpdateCartTextBox();
    }

    private void CreateOrderButton_Click(object sender, EventArgs e)
    {
        if (CurrentCustomer == null || CurrentCustomer.Cart.Items.Count == 0)
        {
            return;
        }

        var orderItems = new ObservableCollection<Item>(CurrentCustomer.Cart.Items);
        var orderItemsList = orderItems.ToList();
        double discountAmount = 0.0;

        if (CurrentCustomer.Discounts != null)
        {
            // Применяем только выбранные скидки.
            for (int i = 0; i < CurrentCustomer.Discounts.Count && i < DiscountsCheckedListBox.Items.Count; i++)
            {
                if (DiscountsCheckedListBox.GetItemChecked(i))
                {
                    IDiscount discount = CurrentCustomer.Discounts[i];
                    discountAmount += discount.Apply(orderItemsList);
                }
            }

            // Обновляем все скидки независимо от того, были ли они отмечены.
            foreach (IDiscount discount in CurrentCustomer.Discounts)
            {
                discount.Update(orderItemsList);
            }
        }

        Order order = CurrentCustomer.IsPriority
            ? new PriorityOrder(
                CurrentCustomer.Address,
                orderItems,
                DateTime.Today.AddDays(1),
                PriorityOrder.DeliveryTimeRanges[0])
            : new Order(CurrentCustomer.Address, orderItems);

        order.DiscountAmount = discountAmount;

        CurrentCustomer.Orders.Add(order);
        CurrentCustomer.Cart.Items.Clear();

        UpdateDiscountsCheckedListBox();
        UpdateCartTextBox();
    }
}
