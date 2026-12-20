using System.ComponentModel;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;
using ObjectOrientedPractics.View.Forms;

namespace ObjectOrientedPractics.View.Tabs;

/// <summary>
/// Предоставляет пользовательский интерфейс для управления списком покупателей и их скидками.
/// </summary>
public partial class CustomersTab : UserControl
{
    private List<Customer> _customers = new List<Customer>();
    private bool _isUpdatingBirthday;

    /// <summary>
    /// Возвращает и задает список покупателей вкладки.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<Customer> Customers
    {
        get
        {
            return _customers;
        }
        set
        {
            ValueValidator.AssertValueNotNull(value, nameof(Customers));
            _customers = value;
            UpdateListBox();
        }
    }

    /// <summary>
    /// Возвращает и задает список товаров магазина для генерации случайных заказов.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<Item> Items { get; set; } = new List<Item>();

    /// <summary>
    /// Создает экземпляр класса <see cref="CustomersTab"/> и инициализирует компоненты.
    /// </summary>
    public CustomersTab()
    {
        InitializeComponent();
        IdTextBox.ReadOnly = true;
        BirthdayDateTimePicker.Enabled = false;
        UpdateDiscountsControlsState();
    }

    private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedIndex == -1)
        {
            IdTextBox.Text = string.Empty;
            FullNameTextBox.Text = string.Empty;
            IsPriorityCheckBox.Checked = false;
            IsPriorityCheckBox.Enabled = false;
            BirthdayDateTimePicker.Enabled = false;
            addressControl1.Address = new Address();
            DiscountsListBox.Items.Clear();
            UpdateDiscountsControlsState();
            return;
        }

        if (CustomersListBox.SelectedItem is not Customer selectedCustomer)
        {
            return;
        }

        IdTextBox.Text = selectedCustomer.Id.ToString();
        FullNameTextBox.Text = selectedCustomer.FullName;
        IsPriorityCheckBox.Enabled = true;
        IsPriorityCheckBox.Checked = selectedCustomer.IsPriority;
        BirthdayDateTimePicker.Enabled = true;
        _isUpdatingBirthday = true;
        BirthdayDateTimePicker.Value = selectedCustomer.Birthday < BirthdayDateTimePicker.MinDate || selectedCustomer.Birthday > BirthdayDateTimePicker.MaxDate
            ? DateTime.Today
            : selectedCustomer.Birthday;
        _isUpdatingBirthday = false;
        addressControl1.Address = selectedCustomer.Address;

        UpdateDiscountsListBox(selectedCustomer);
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        Customer newCustomer = new Customer();
        newCustomer.FullName = $"Покупатель {newCustomer.Id}";
        newCustomer.Address = new Address();
        _customers.Add(newCustomer);
        CustomersListBox.Items.Add(newCustomer);
        CustomersListBox.SelectedItem = newCustomer;
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedIndex == -1)
        {
            return;
        }

        int selectedIndex = CustomersListBox.SelectedIndex;
        _customers.RemoveAt(selectedIndex);
        CustomersListBox.Items.RemoveAt(selectedIndex);

        if (CustomersListBox.Items.Count > 0)
        {
            if (selectedIndex >= CustomersListBox.Items.Count)
            {
                selectedIndex = CustomersListBox.Items.Count - 1;
            }

            CustomersListBox.SelectedIndex = selectedIndex;
        }
    }

    private void FullNameTextBox_TextChanged(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedIndex == -1)
        {
            return;
        }

        if (CustomersListBox.SelectedItem is Customer selectedItem)
        {
            try
            {
                selectedItem.FullName = FullNameTextBox.Text;
                FullNameTextBox.BackColor = Color.White;
                int selectionStart = FullNameTextBox.SelectionStart;
                int index = CustomersListBox.SelectedIndex;
                CustomersListBox.Items[index] = selectedItem;
                FullNameTextBox.SelectionStart = selectionStart;
            }
            catch (Exception)
            {
                FullNameTextBox.BackColor = Color.Red;
            }
        }
    }

    private void GenerateButton_Click(object sender, EventArgs e)
    {
        Customer randomCustomer = CustomerFactory.GenerateCustomer();
        _customers.Add(randomCustomer);
        CustomersListBox.Items.Add(randomCustomer);
        CustomersListBox.SelectedItem = randomCustomer;
    }

    private void GenerateOrderButton_Click(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedItem is not Customer selectedCustomer)
        {
            return;
        }

        Order randomOrder = CustomerFactory.GenerateOrder(selectedCustomer, Items);
        selectedCustomer.Orders.Add(randomOrder);
    }

    private void IsPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedItem is not Customer selectedCustomer)
        {
            return;
        }

        selectedCustomer.IsPriority = IsPriorityCheckBox.Checked;
    }

    private void AddDiscountButton_Click(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedItem is not Customer selectedCustomer)
        {
            return;
        }

        using var addDiscountForm = new AddDiscountForm();
        if (addDiscountForm.ShowDialog(FindForm()) == DialogResult.OK)
        {
            var newDiscount = new PercentDiscount(addDiscountForm.SelectedCategory);
            selectedCustomer.Discounts.Add(newDiscount);
            UpdateDiscountsListBox(selectedCustomer);
            DiscountsListBox.SelectedIndex = DiscountsListBox.Items.Count - 1;
        }
    }

    private void RemoveDiscountButton_Click(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedItem is not Customer selectedCustomer)
        {
            return;
        }

        int selectedIndex = DiscountsListBox.SelectedIndex;
        if (selectedIndex < 0 || selectedIndex >= selectedCustomer.Discounts.Count)
        {
            return;
        }

        // Накопительная скидка обязательна для каждого покупателя и не может быть удалена.
        if (selectedCustomer.Discounts[selectedIndex] is PointsDiscount or BirthdayDiscount)
        {
            return;
        }

        selectedCustomer.Discounts.RemoveAt(selectedIndex);
        UpdateDiscountsListBox(selectedCustomer);

        if (DiscountsListBox.Items.Count > 0)
        {
            DiscountsListBox.SelectedIndex = Math.Min(selectedIndex, DiscountsListBox.Items.Count - 1);
        }
    }

    private void DiscountsListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateDiscountsControlsState();
    }

    private void UpdateDiscountsListBox(Customer customer)
    {
        DiscountsListBox.Items.Clear();

        if (customer.Discounts == null)
        {
            customer.Discounts = new List<IDiscount> { new PointsDiscount() };
        }

        // Гарантируем, что накопительная скидка всегда идет первой.
        var pointsDiscount = customer.Discounts.FirstOrDefault(d => d is PointsDiscount);
        if (pointsDiscount == null)
        {
            pointsDiscount = new PointsDiscount();
            customer.Discounts.Insert(0, pointsDiscount);
        }
        else if (customer.Discounts.IndexOf(pointsDiscount) != 0)
        {
            customer.Discounts.Remove(pointsDiscount);
            customer.Discounts.Insert(0, pointsDiscount);
        }

        // Гарантируем, что скидка по дню рождения всегда присутствует и синхронизирована с датой рождения.
        var birthdayDiscount = customer.Discounts.OfType<BirthdayDiscount>().FirstOrDefault();
        if (birthdayDiscount == null)
        {
            birthdayDiscount = new BirthdayDiscount(customer.Birthday);
            customer.Discounts.Insert(1, birthdayDiscount);
        }
        else
        {
            birthdayDiscount.Birthday = customer.Birthday;
        }

        foreach (var discount in customer.Discounts)
        {
            DiscountsListBox.Items.Add(discount.Info);
        }

        UpdateDiscountsControlsState();
    }

    private void UpdateDiscountsControlsState()
    {
        var selectedCustomer = CustomersListBox.SelectedItem as Customer;
        bool hasCustomer = selectedCustomer != null;
        AddDiscountButton.Enabled = hasCustomer;

        bool canRemove = false;
        if (hasCustomer &&
            DiscountsListBox.SelectedIndex >= 0 &&
            DiscountsListBox.SelectedIndex < selectedCustomer!.Discounts.Count)
        {
            canRemove = selectedCustomer.Discounts[DiscountsListBox.SelectedIndex] is not (PointsDiscount or BirthdayDiscount);
        }

        RemoveDiscountButton.Enabled = canRemove;
    }


    private void BirthdayDateTimePicker_ValueChanged(object sender, EventArgs e)
    {
        if (_isUpdatingBirthday || CustomersListBox.SelectedItem is not Customer selectedCustomer)
        {
            return;
        }

        selectedCustomer.Birthday = BirthdayDateTimePicker.Value.Date;
        UpdateDiscountsListBox(selectedCustomer);
    }

    private void UpdateListBox()
    {
        CustomersListBox.Items.Clear();

        foreach (var item in _customers)
        {
            CustomersListBox.Items.Add(item);
        }
    }
}
