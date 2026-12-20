using System.Collections.ObjectModel;
using ObjectOrientedPractics.Model.Enums;
using System.ComponentModel;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.View.Tabs;

/// <summary>
/// Предоставляет пользовательский интерфейс для управления списком товаров с поиском и сортировкой.
/// </summary>
public partial class ItemsTab : UserControl
{
    private const string SortByNameOption = "Name";
    private const string SortByCostAscOption = "Cost (Ascending)";
    private const string SortByCostDescOption = "Cost (Descending)";

    private ObservableCollection<Item> _items = new ObservableCollection<Item>();

    /// <summary>
    /// Возникает при добавлении, удалении или редактировании товара.
    /// </summary>
    public event EventHandler<EventArgs>? ItemsChanged;
    private List<Item> _displayedItems = new List<Item>();
    private bool _isUpdatingListBox;

    /// <summary>
    /// Возвращает и задает список товаров вкладки.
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
            ValueValidator.AssertValueNotNull(value, nameof(Items));
            _items = value;
            UpdateDisplayedItems();
        }
    }

    /// <summary>
    /// Создает экземпляр класса <see cref="ItemsTab"/> и инициализирует компоненты.
    /// </summary>
    public ItemsTab()
    {
        InitializeComponent();
        IdTextBox.ReadOnly = true;

        var categories = Enum.GetValues(typeof(Category));
        foreach (var category in categories)
        {
            CategoryComboBox.Items.Add(category);
        }

        OrderByComboBox.Items.AddRange(new object[]
        {
            SortByNameOption,
            SortByCostAscOption,
            SortByCostDescOption
        });
        OrderByComboBox.SelectedIndex = 0;
    }

    private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isUpdatingListBox)
        {
            return;
        }

        if (ItemsListBox.SelectedIndex == -1 || ItemsListBox.SelectedIndex >= _displayedItems.Count)
        {
            ClearItemFields();
            return;
        }

        Item selectedItem = _displayedItems[ItemsListBox.SelectedIndex];
        IdTextBox.Text = selectedItem.Id.ToString();
        CostTextBox.Text = selectedItem.Cost.ToString();
        NameTextBox.Text = selectedItem.Name;
        InfoTextBox.Text = selectedItem.Info;
        CategoryComboBox.SelectedItem = selectedItem.Category;
    }

    private void ClearItemFields()
    {
        IdTextBox.Text = string.Empty;
        CostTextBox.Text = string.Empty;
        NameTextBox.Text = string.Empty;
        InfoTextBox.Text = string.Empty;
        CategoryComboBox.SelectedIndex = -1;
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        Item newItem = new Item();
        newItem.Name = $"Товар {newItem.Id}";
        newItem.Cost = 100;
        newItem.Info = "Описание товара";
        newItem.Category = Category.Electronics;

        _items.Add(newItem);
        UpdateDisplayedItems(newItem);
        ItemsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        if (ItemsListBox.SelectedIndex == -1 || ItemsListBox.SelectedIndex >= _displayedItems.Count)
        {
            return;
        }

        int displayIndex = ItemsListBox.SelectedIndex;
        Item itemToRemove = _displayedItems[displayIndex];
        int sourceIndex = _items.IndexOf(itemToRemove);
        if (sourceIndex >= 0)
        {
            _items.RemoveAt(sourceIndex);
        }

        UpdateDisplayedItems();

        if (_displayedItems.Count > 0)
        {
            if (displayIndex >= _displayedItems.Count)
            {
                displayIndex = _displayedItems.Count - 1;
            }

            ItemsListBox.SelectedIndex = displayIndex;
        }
        else
        {
            ClearItemFields();
        }

        ItemsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void GenerateButton_Click(object sender, EventArgs e)
    {
        Item randomItem = ItemFactory.GenerateItem();
        _items.Add(randomItem);
        UpdateDisplayedItems(randomItem);
        ItemsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void CostTextBox_TextChanged(object sender, EventArgs e)
    {
        if (_isUpdatingListBox || ItemsListBox.SelectedIndex == -1 || ItemsListBox.SelectedIndex >= _displayedItems.Count)
        {
            return;
        }

        Item selectedItem = _displayedItems[ItemsListBox.SelectedIndex];
        try
        {
            selectedItem.Cost = double.Parse(CostTextBox.Text);
            CostTextBox.BackColor = Color.White;
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception)
        {
            CostTextBox.BackColor = Color.Red;
        }
    }

    private void NameTextBox_TextChanged(object sender, EventArgs e)
    {
        if (_isUpdatingListBox || ItemsListBox.SelectedIndex == -1 || ItemsListBox.SelectedIndex >= _displayedItems.Count)
        {
            return;
        }

        Item selectedItem = _displayedItems[ItemsListBox.SelectedIndex];
        try
        {
            selectedItem.Name = NameTextBox.Text;
            NameTextBox.BackColor = Color.White;
            int selectionStart = NameTextBox.SelectionStart;
            int index = ItemsListBox.SelectedIndex;
            _isUpdatingListBox = true;
            ItemsListBox.Items[index] = selectedItem;
            _isUpdatingListBox = false;
            NameTextBox.SelectionStart = selectionStart;
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception)
        {
            _isUpdatingListBox = false;
            NameTextBox.BackColor = Color.Red;
        }
    }

    private void InfoTextBox_TextChanged(object sender, EventArgs e)
    {
        if (_isUpdatingListBox || ItemsListBox.SelectedIndex == -1 || ItemsListBox.SelectedIndex >= _displayedItems.Count)
        {
            return;
        }

        Item selectedItem = _displayedItems[ItemsListBox.SelectedIndex];
        try
        {
            selectedItem.Info = InfoTextBox.Text;
            InfoTextBox.BackColor = Color.White;
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception)
        {
            InfoTextBox.BackColor = Color.Red;
        }
    }

    private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isUpdatingListBox || ItemsListBox.SelectedIndex == -1 || ItemsListBox.SelectedIndex >= _displayedItems.Count)
        {
            return;
        }

        Item selectedItem = _displayedItems[ItemsListBox.SelectedIndex];
        if (CategoryComboBox.SelectedItem is Category selectedCategory && selectedItem.Category != selectedCategory)
        {
            selectedItem.Category = selectedCategory;
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void FindTextBox_TextChanged(object sender, EventArgs e)
    {
        UpdateDisplayedItems();
    }

    private void OrderByComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateDisplayedItems();
    }

    private void UpdateDisplayedItems(Item? itemToSelect = null)
    {
        Item? currentSelected = itemToSelect;
        if (currentSelected == null && ItemsListBox.SelectedIndex >= 0 && ItemsListBox.SelectedIndex < _displayedItems.Count)
        {
            currentSelected = _displayedItems[ItemsListBox.SelectedIndex];
        }

        string query = FindTextBox?.Text.Trim() ?? string.Empty;
        List<Item> filtered = string.IsNullOrEmpty(query)
            ? new List<Item>(_items)
            : DataTools.Filter(_items.ToList(), item => item.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

        Func<Item, Item, bool> comparer = OrderByComboBox?.SelectedItem?.ToString() switch
        {
            SortByCostAscOption => DataTools.CompareItemsByCostAscending,
            SortByCostDescOption => DataTools.CompareItemsByCostDescending,
            _ => DataTools.CompareItemsByName
        };

        _displayedItems = DataTools.Sort(filtered, comparer);

        _isUpdatingListBox = true;
        try
        {
            ItemsListBox.Items.Clear();
            foreach (var item in _displayedItems)
            {
                ItemsListBox.Items.Add(item);
            }

            if (currentSelected != null)
            {
                int newIndex = _displayedItems.IndexOf(currentSelected);
                if (newIndex >= 0)
                {
                    ItemsListBox.SelectedIndex = newIndex;
                }
                else
                {
                    ItemsListBox.SelectedIndex = -1;
                    ClearItemFields();
                }
            }
        }
        finally
        {
            _isUpdatingListBox = false;
        }

        if (itemToSelect != null && ItemsListBox.SelectedIndex >= 0)
        {
            ItemsListBox_SelectedIndexChanged(this, EventArgs.Empty);
        }
    }
}
