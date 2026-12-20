using System.Collections.ObjectModel;
using System.ComponentModel;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.View.Tabs;

/// <summary>
/// Предоставляет пользовательский интерфейс для просмотра, поиска, сортировки и управления заказами.
/// </summary>
public partial class OrdersTab : UserControl
{
    private record OrderRowEntry(Order Order, Customer Customer);

    private ObservableCollection<Customer> _customers = new ObservableCollection<Customer>();
    private List<OrderRowEntry> _allEntries = new List<OrderRowEntry>();
    private List<OrderRowEntry> _displayedEntries = new List<OrderRowEntry>();

    private string? _sortColumnName;
    private bool _sortAscending = true;
    private bool _isUpdatingSortComboBox;

    /// <summary>
    /// Возвращает и задает список покупателей магазина.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ObservableCollection<Customer> Customers
    {
        get { return _customers; }
        set
        {
            _customers = value;
            UpdateOrders();
        }
    }

    public OrdersTab()
    {
        InitializeComponent();
        orderControl1.StatusChanged += OrderControl1_StatusChanged;

        OrderByComboBox.Items.AddRange(new object[]
        {
            "Default",
            "Id (Ascending)",
            "Id (Descending)",
            "Date (Newest)",
            "Date (Oldest)",
            "Customer (A-Z)",
            "Amount (Ascending)",
            "Amount (Descending)",
            "Total (Ascending)",
            "Total (Descending)",
            "Status"
        });
        OrderByComboBox.SelectedIndex = 0;
    }

    /// <summary>
    /// Обновляет данные на вкладке при переключении на нее.
    /// </summary>
    public void RefreshData()
    {
        UpdateOrders();
    }

    /// <summary>
    /// Собирает заказы всех покупателей в общий список и обновляет таблицу.
    /// </summary>
    private void UpdateOrders()
    {
        _allEntries.Clear();

        if (_customers != null)
        {
            foreach (var customer in _customers)
            {
                if (customer.Orders == null) continue;

                foreach (var order in customer.Orders)
                {
                    _allEntries.Add(new OrderRowEntry(order, customer));
                }
            }
        }

        ApplyFilterAndSort();
    }

    /// <summary>
    /// Применяет фильтрацию и сортировку к списку заказов через обобщённые методы <see cref="DataTools"/>.
    /// </summary>
    private void ApplyFilterAndSort()
    {
        string query = FindTextBox.Text.Trim();
        List<OrderRowEntry> result = new List<OrderRowEntry>(_allEntries);

        if (ShowOnlyPriorityCheckBox.Checked)
        {
            result = DataTools.Filter(result, entry => entry.Order is PriorityOrder);
        }

        if (!string.IsNullOrEmpty(query))
        {
            // Единый предикат гарантирует, что каждый подходящий заказ попадёт в результат ровно один раз.
            result = DataTools.Filter(result, entry => MatchesQuery(entry, query));
        }

        Func<OrderRowEntry, OrderRowEntry, bool>? comparer = GetComparer();

        _displayedEntries = comparer != null
            ? DataTools.Sort(result, comparer)
            : result;

        RenderTable();
    }

    private Func<OrderRowEntry, OrderRowEntry, bool>? GetComparer()
    {
        if (!string.IsNullOrEmpty(_sortColumnName))
        {
            return _sortColumnName switch
            {
                nameof(IdColumn) => (a, b) => _sortAscending ? a.Order.Id < b.Order.Id : a.Order.Id > b.Order.Id,
                nameof(AmountColumn) => (a, b) => _sortAscending ? a.Order.Amount < b.Order.Amount : a.Order.Amount > b.Order.Amount,
                nameof(TotalColumn) => (a, b) => _sortAscending ? a.Order.Total < b.Order.Total : a.Order.Total > b.Order.Total,
                _ => null
            };
        }

        return OrderByComboBox.SelectedIndex switch
        {
            1 => (a, b) => a.Order.Id < b.Order.Id,
            2 => (a, b) => a.Order.Id > b.Order.Id,
            3 => (a, b) => CompareDates(a.Order.Date.ToString(), b.Order.Date.ToString()) > 0,
            4 => (a, b) => CompareDates(a.Order.Date.ToString(), b.Order.Date.ToString()) < 0,
            5 => (a, b) => string.Compare(a.Customer.FullName, b.Customer.FullName, StringComparison.OrdinalIgnoreCase) < 0,
            6 => (a, b) => a.Order.Amount < b.Order.Amount,
            7 => (a, b) => a.Order.Amount > b.Order.Amount,
            8 => (a, b) => a.Order.Total < b.Order.Total,
            9 => (a, b) => a.Order.Total > b.Order.Total,
            10 => (a, b) => string.Compare(a.Order.Status.ToString(), b.Order.Status.ToString(), StringComparison.OrdinalIgnoreCase) < 0,
            _ => null
        };
    }

    private static int CompareDates(string? first, string? second)
    {
        if (DateTime.TryParse(first, out var d1) && DateTime.TryParse(second, out var d2))
        {
            return d1.CompareTo(d2);
        }

        return string.Compare(first, second, StringComparison.OrdinalIgnoreCase);
    }

    private static bool MatchesQuery(OrderRowEntry entry, string query)
    {
        return entry.Order.Id.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)
            || entry.Customer.FullName.Contains(query, StringComparison.OrdinalIgnoreCase)
            || FormatAddress(entry.Order.Address).Contains(query, StringComparison.OrdinalIgnoreCase)
            || entry.Order.Status.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)
            || entry.Order.Amount.ToString("F2").Contains(query, StringComparison.OrdinalIgnoreCase)
            || entry.Order.Total.ToString("F2").Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Отрисовывает отфильтрованные и отсортированные заказы в таблице.
    /// </summary>
    private void RenderTable()
    {
        OrdersDataGridView.Rows.Clear();

        foreach (var entry in _displayedEntries)
        {
            string priorityMark = entry.Order is PriorityOrder ? "★" : string.Empty;

            OrdersDataGridView.Rows.Add(
                priorityMark,
                entry.Order.Id,
                entry.Order.Date,
                entry.Customer.FullName,
                FormatAddress(entry.Order.Address),
                entry.Order.Amount.ToString("F2"),
                entry.Order.Total.ToString("F2"),
                entry.Order.Status
            );
        }

        if (_displayedEntries.Count == 0)
        {
            orderControl1.Order = null;
        }
    }

    private static string FormatAddress(Address address)
    {
        return $"{address.Index}, {address.Country}, {address.City}, " +
               $"{address.Street}, {address.Building}, {address.Apartment}";
    }

    private void OrdersDataGridView_SelectionChanged(object sender, EventArgs e)
    {
        if (OrdersDataGridView.SelectedRows.Count == 0)
        {
            orderControl1.Order = null;
            return;
        }

        int index = OrdersDataGridView.SelectedRows[0].Index;
        if (index < 0 || index >= _displayedEntries.Count)
        {
            orderControl1.Order = null;
            return;
        }

        orderControl1.Order = _displayedEntries[index].Order;
    }

    private void OrderControl1_StatusChanged(object? sender, EventArgs e)
    {
        if (OrdersDataGridView.SelectedRows.Count == 0 || orderControl1.Order == null)
        {
            return;
        }

        int rowIndex = OrdersDataGridView.SelectedRows[0].Index;
        OrdersDataGridView.Rows[rowIndex].Cells[2].Value = orderControl1.Order.Date;
        OrdersDataGridView.Rows[rowIndex].Cells[7].Value = orderControl1.Order.Status;
    }

    private void FindTextBox_TextChanged(object sender, EventArgs e)
    {
        ApplyFilterAndSort();
    }

    private void ShowOnlyPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        ApplyFilterAndSort();
    }

    private void OrderByComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isUpdatingSortComboBox)
        {
            return;
        }

        _sortColumnName = null;
        ApplyFilterAndSort();
    }

    private void OrdersDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        string columnName = OrdersDataGridView.Columns[e.ColumnIndex].Name;

        if (columnName != nameof(IdColumn) &&
            columnName != nameof(AmountColumn) &&
            columnName != nameof(TotalColumn))
        {
            return;
        }

        if (_sortColumnName == columnName)
        {
            _sortAscending = !_sortAscending;
        }
        else
        {
            _sortColumnName = columnName;
            _sortAscending = true;
        }

        _isUpdatingSortComboBox = true;
        OrderByComboBox.SelectedIndex = 0;
        _isUpdatingSortComboBox = false;

        ApplyFilterAndSort();
    }
}