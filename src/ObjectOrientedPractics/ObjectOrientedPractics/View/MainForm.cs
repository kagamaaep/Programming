using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Services;
using ObjectOrientedPractics.View.Tabs;

namespace ObjectOrientedPractics.View;

/// <summary>
/// Предоставляет главное окно приложения, содержащее вкладки для управления товарами, покупателями, корзинами и заказами.
/// </summary>
public partial class MainForm : Form
{
    private Store _store;
    private ItemsTab _itemsTab;
    private CustomersTab _customersTab;

    public MainForm()
    {
        InitializeComponent();

        _store = ProjectSerializer.LoadStore();

        _itemsTab = new ItemsTab();
        _itemsTab.Dock = DockStyle.Fill;
        tabPage1.Controls.Add(_itemsTab);

        _customersTab = new CustomersTab();
        _customersTab.Dock = DockStyle.Fill;
        tabPage2.Controls.Add(_customersTab);

        _itemsTab.Items = _store.Items;
        _customersTab.Customers = _store.Customers;
        _customersTab.Items = _store.Items;
        cartsTab1.Items = _store.Items;
        cartsTab1.Customers = _store.Customers;
        ordersTab1.Customers = _store.Customers;

        var priorityTabPage = new TabPage("Priority Orders");
        var priorityOrdersTab = new PriorityOrdersTab { Dock = DockStyle.Fill };
        priorityTabPage.Controls.Add(priorityOrdersTab);
        tabControl1.TabPages.Add(priorityTabPage);

        _itemsTab.ItemsChanged += ItemsTab_ItemsChanged;
        _store.Items.CollectionChanged += (s, e) =>
            System.Diagnostics.Debug.WriteLine($"Store.Items changed: {e.Action}");
        _store.Customers.CollectionChanged += (s, e) =>
            System.Diagnostics.Debug.WriteLine($"Store.Customers changed: {e.Action}");
        FormClosing += MainForm_FormClosing;
    }

    private void ItemsTab_ItemsChanged(object? sender, EventArgs e)
    {
        cartsTab1.RefreshData();
        ordersTab1.RefreshData();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        ProjectSerializer.SaveStore(_store);
    }
}