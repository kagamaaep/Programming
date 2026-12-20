using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.View.Forms;

/// <summary>
/// Предоставляет диалоговое окно для выбора категории новой процентной скидки.
/// </summary>
public partial class AddDiscountForm : Form
{
    /// <summary>
    /// Возвращает выбранную категорию товаров для процентной скидки.
    /// </summary>
    public Category SelectedCategory =>
        CategoryComboBox.SelectedItem is Category category ? category : Category.Electronics;

    /// <summary>
    /// Создает экземпляр класса <see cref="AddDiscountForm"/> и инициализирует список категорий.
    /// </summary>
    public AddDiscountForm()
    {
        InitializeComponent();

        foreach (var category in Enum.GetValues(typeof(Category)))
        {
            CategoryComboBox.Items.Add(category);
        }

        if (CategoryComboBox.Items.Count > 0)
        {
            CategoryComboBox.SelectedIndex = 0;
        }
    }

    private void OkButton_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private void CancelButton_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
