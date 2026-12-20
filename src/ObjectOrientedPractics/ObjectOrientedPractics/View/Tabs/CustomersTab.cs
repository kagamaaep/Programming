using System.Collections.ObjectModel;
using System.ComponentModel;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;
using ObjectOrientedPractics.View.Forms;

namespace ObjectOrientedPractics.View.Tabs;

/// <summary>
/// Предоставляет пользовательский интерфейс для управления списком покупателей, их скидками, поиском и сортировкой.
/// </summary>
public partial class CustomersTab : UserControl
{
    private const string SortByNameAscOption = "Name (Ascending)";
    private const string SortByNameDescOption = "Name (Descending)";
    private const string SortByIdOption = "ID";

    private ObservableCollection<Customer> _customers = new ObservableCollection<Customer>();
    private List<Customer> _displayedCustomers = new List<Customer>();
    private bool _isUpdatingBirthday;
    private bool _isUpdatingListBox;

    /// <summary>
    /// Возвращает и задает список покупателей вкладки.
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
            ValueValidator.AssertValueNotNull(value, nameof(Customers));
            _customers = value;
            UpdateDisplayedCustomers();
        }
    }

    /// <summary>
    /// Возвращает и задает список товаров магазина для генерации случайных заказов.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ObservableCollection<Item> Items { get; set; } = new ObservableCollection<Item>();

    /// <summary>
    /// Создает экземпляр класса <see cref="CustomersTab"/> и инициализирует компоненты.
    /// </summary>
    public CustomersTab()
    {
        InitializeComponent();
        IdTextBox.ReadOnly = true;
        BirthdayDateTimePicker.Enabled = false;
        OrderByComboBox.Items.AddRange(new object[]
        {
            SortByNameAscOption,
            SortByNameDescOption,
            SortByIdOption
        });
        OrderByComboBox.SelectedIndex = 0;
        UpdateDiscountsControlsState();
    }

    private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isUpdatingListBox)
        {
            return;
        }

        if (CustomersListBox.SelectedIndex == -1 || CustomersListBox.SelectedIndex >= _displayedCustomers.Count)
        {
            ClearCustomerFields();
            return;
        }

        Customer selectedCustomer = _displayedCustomers[CustomersListBox.SelectedIndex];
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

    private void ClearCustomerFields()
    {
        IdTextBox.Text = string.Empty;
        FullNameTextBox.Text = string.Empty;
        IsPriorityCheckBox.Checked = false;
        IsPriorityCheckBox.Enabled = false;
        BirthdayDateTimePicker.Enabled = false;
        addressControl1.Address = new Address();
        DiscountsListBox.Items.Clear();
        UpdateDiscountsControlsState();
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        Customer newCustomer = new Customer();
        newCustomer.FullName = $"Покупатель {newCustomer.Id}";
        newCustomer.Address = new Address();
        _customers.Add(newCustomer);
        UpdateDisplayedCustomers(newCustomer);
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedIndex == -1 || CustomersListBox.SelectedIndex >= _displayedCustomers.Count)
        {
            return;
        }

        int displayIndex = CustomersListBox.SelectedIndex;
        Customer customerToRemove = _displayedCustomers[displayIndex];
        int sourceIndex = _customers.IndexOf(customerToRemove);
        if (sourceIndex >= 0)
        {
            _customers.RemoveAt(sourceIndex);
        }

        UpdateDisplayedCustomers();

        if (_displayedCustomers.Count > 0)
        {
            if (displayIndex >= _displayedCustomers.Count)
            {
                displayIndex = _displayedCustomers.Count - 1;
            }

            CustomersListBox.SelectedIndex = displayIndex;
        }
        else
        {
            ClearCustomerFields();
        }
    }

    private void FullNameTextBox_TextChanged(object sender, EventArgs e)
    {
        if (_isUpdatingListBox || CustomersListBox.SelectedIndex == -1 || CustomersListBox.SelectedIndex >= _displayedCustomers.Count)
        {
            return;
        }

        Customer selectedCustomer = _displayedCustomers[CustomersListBox.SelectedIndex];
        try
        {
            selectedCustomer.FullName = FullNameTextBox.Text;
            FullNameTextBox.BackColor = Color.White;
            int selectionStart = FullNameTextBox.SelectionStart;
            int index = CustomersListBox.SelectedIndex;
            _isUpdatingListBox = true;
            CustomersListBox.Items[index] = selectedCustomer;
            _isUpdatingListBox = false;
            FullNameTextBox.SelectionStart = selectionStart;
        }
        catch (Exception)
        {
            _isUpdatingListBox = false;
            FullNameTextBox.BackColor = Color.Red;
        }
    }

    private void GenerateButton_Click(object sender, EventArgs e)
    {
        Customer randomCustomer = CustomerFactory.GenerateCustomer();
        _customers.Add(randomCustomer);
        UpdateDisplayedCustomers(randomCustomer);
    }

    private void IsPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        if (_isUpdatingListBox || CustomersListBox.SelectedIndex == -1 || CustomersListBox.SelectedIndex >= _displayedCustomers.Count)
        {
            return;
        }

        _displayedCustomers[CustomersListBox.SelectedIndex].IsPriority = IsPriorityCheckBox.Checked;
    }

    private void AddDiscountButton_Click(object sender, EventArgs e)
    {
        if (CustomersListBox.SelectedIndex == -1 || CustomersListBox.SelectedIndex >= _displayedCustomers.Count)
        {
            return;
        }

        Customer selectedCustomer = _displayedCustomers[CustomersListBox.SelectedIndex];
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
        if (CustomersListBox.SelectedIndex == -1 || CustomersListBox.SelectedIndex >= _displayedCustomers.Count)
        {
            return;
        }

        Customer selectedCustomer = _displayedCustomers[CustomersListBox.SelectedIndex];
        int selectedIndex = DiscountsListBox.SelectedIndex;
        if (selectedIndex < 0 || selectedIndex >= selectedCustomer.Discounts.Count)
        {
            return;
        }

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
        Customer? selectedCustomer = CustomersListBox.SelectedIndex >= 0 && CustomersListBox.SelectedIndex < _displayedCustomers.Count
            ? _displayedCustomers[CustomersListBox.SelectedIndex]
            : null;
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
        if (_isUpdatingBirthday || _isUpdatingListBox || CustomersListBox.SelectedIndex == -1 || CustomersListBox.SelectedIndex >= _displayedCustomers.Count)
        {
            return;
        }

        Customer selectedCustomer = _displayedCustomers[CustomersListBox.SelectedIndex];
        selectedCustomer.Birthday = BirthdayDateTimePicker.Value.Date;
        UpdateDiscountsListBox(selectedCustomer);
    }

    private void FindTextBox_TextChanged(object sender, EventArgs e)
    {
        UpdateDisplayedCustomers();
    }

    private void OrderByComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateDisplayedCustomers();
    }

    private void UpdateDisplayedCustomers(Customer? customerToSelect = null)
    {
        Customer? currentSelected = customerToSelect;
        if (currentSelected == null && CustomersListBox.SelectedIndex >= 0 && CustomersListBox.SelectedIndex < _displayedCustomers.Count)
        {
            currentSelected = _displayedCustomers[CustomersListBox.SelectedIndex];
        }

        string query = FindTextBox?.Text.Trim() ?? string.Empty;
        List<Customer> filtered = string.IsNullOrEmpty(query)
            ? new List<Customer>(_customers)
            : DataTools.Filter(_customers.ToList(), customer =>
                customer.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                customer.Id.ToString().Contains(query, StringComparison.OrdinalIgnoreCase));

        Func<Customer, Customer, bool> comparer = OrderByComboBox?.SelectedItem?.ToString() switch
        {
            SortByNameDescOption => DataTools.CompareCustomersByNameDescending,
            SortByIdOption => DataTools.CompareCustomersById,
            _ => DataTools.CompareCustomersByNameAscending
        };

        _displayedCustomers = DataTools.Sort(filtered, comparer);

        _isUpdatingListBox = true;
        try
        {
            CustomersListBox.Items.Clear();
            foreach (var customer in _displayedCustomers)
            {
                CustomersListBox.Items.Add(customer);
            }

            if (currentSelected != null)
            {
                int newIndex = _displayedCustomers.IndexOf(currentSelected);
                if (newIndex >= 0)
                {
                    CustomersListBox.SelectedIndex = newIndex;
                }
                else
                {
                    CustomersListBox.SelectedIndex = -1;
                    ClearCustomerFields();
                }
            }
        }
        finally
        {
            _isUpdatingListBox = false;
        }

        if (customerToSelect != null && CustomersListBox.SelectedIndex >= 0)
        {
            CustomersListBox_SelectedIndexChanged(this, EventArgs.Empty);
        }
    }
}
