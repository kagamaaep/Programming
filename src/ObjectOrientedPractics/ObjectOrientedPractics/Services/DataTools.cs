using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Services;

/// <summary>
/// Предоставляет обобщённые методы фильтрации и сортировки коллекций с использованием делегатов.
/// </summary>
public static class DataTools
{
    /// <summary>
    /// Фильтрует список элементов по заданному предикату без использования LINQ.
    /// </summary>
    /// <typeparam name="T">Тип элементов списка.</typeparam>
    /// <param name="items">Исходный список элементов.</param>
    /// <param name="filter">Делегат-критерий фильтрации.</param>
    /// <returns>Новый список элементов, удовлетворяющих критерию.</returns>
    public static List<T> Filter<T>(List<T> items, Func<T, bool> filter)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(filter);

        var result = new List<T>();
        foreach (var item in items)
        {
            if (filter(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    /// <summary>
    /// Сортирует список элементов по заданному правилу сравнения и возвращает новый упорядоченный список.
    /// </summary>
    /// <typeparam name="T">Тип элементов списка.</typeparam>
    /// <param name="items">Исходный список элементов.</param>
    /// <param name="compare">
    /// Делегат сравнения: должен возвращать <c>true</c>, если первый элемент должен идти раньше второго.
    /// </param>
    /// <returns>Новый отсортированный список.</returns>
    public static List<T> Sort<T>(List<T> items, Func<T, T, bool> compare)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(compare);

        var result = new List<T>(items);
        for (int i = 0; i < result.Count; i++)
        {
            for (int j = 1; j < result.Count - i; j++)
            {
                if (compare(result[j], result[j - 1]))
                {
                    (result[j], result[j - 1]) = (result[j - 1], result[j]);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// Критерий фильтрации: стоимость товара выше 5000.
    /// </summary>
    public static bool FilterCostAbove5000(Item item)
    {
        return item.Cost > 5000;
    }

    /// <summary>
    /// Критерий фильтрации: товар относится к первой категории перечисления <see cref="Category"/>.
    /// </summary>
    public static bool FilterFirstCategory(Item item)
    {
        var firstCategory = Enum.GetValues<Category>()[0];
        return item.Category == firstCategory;
    }

    /// <summary>
    /// Критерий сравнения товаров по имени (по возрастанию).
    /// </summary>
    public static bool CompareItemsByName(Item first, Item second)
    {
        return string.Compare(first.Name, second.Name, StringComparison.OrdinalIgnoreCase) < 0;
    }

    /// <summary>
    /// Критерий сравнения товаров по возрастанию стоимости.
    /// </summary>
    public static bool CompareItemsByCostAscending(Item first, Item second)
    {
        return first.Cost < second.Cost;
    }

    /// <summary>
    /// Критерий сравнения товаров по убыванию стоимости.
    /// </summary>
    public static bool CompareItemsByCostDescending(Item first, Item second)
    {
        return first.Cost > second.Cost;
    }

    /// <summary>
    /// Критерий сравнения покупателей по имени (А–Я).
    /// </summary>
    public static bool CompareCustomersByNameAscending(Customer first, Customer second)
    {
        return string.Compare(first.FullName, second.FullName, StringComparison.OrdinalIgnoreCase) < 0;
    }

    /// <summary>
    /// Критерий сравнения покупателей по имени (Я–А).
    /// </summary>
    public static bool CompareCustomersByNameDescending(Customer first, Customer second)
    {
        return string.Compare(first.FullName, second.FullName, StringComparison.OrdinalIgnoreCase) > 0;
    }

    /// <summary>
    /// Критерий сравнения покупателей по идентификатору (по возрастанию).
    /// </summary>
    public static bool CompareCustomersById(Customer first, Customer second)
    {
        return first.Id < second.Id;
    }
}
