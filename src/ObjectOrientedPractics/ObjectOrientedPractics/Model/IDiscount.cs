using System.Text.Json.Serialization;
using ObjectOrientedPractics.Model.Discounts;

namespace ObjectOrientedPractics.Model;

/// <summary>
/// Определяет общий интерфейс для всех типов скидок.
/// </summary>
[JsonDerivedType(typeof(PointsDiscount), typeDiscriminator: "points")]
[JsonDerivedType(typeof(PercentDiscount), typeDiscriminator: "percent")]
[JsonDerivedType(typeof(BirthdayDiscount), typeDiscriminator: "birthday")]
public interface IDiscount : ICloneable
{
    /// <summary>
    /// Возвращает текстовую информацию о скидке.
    /// </summary>
    string Info { get; }

    /// <summary>
    /// Вычисляет размер доступной скидки для переданного списка товаров без списания.
    /// </summary>
    /// <param name="items">Список товаров.</param>
    /// <returns>Размер скидки.</returns>
    double Calculate(List<Item> items);

    /// <summary>
    /// Применяет скидку к переданному списку товаров (со списанием, если применимо).
    /// </summary>
    /// <param name="items">Список товаров.</param>
    /// <returns>Размер применённой скидки.</returns>
    double Apply(List<Item> items);

    /// <summary>
    /// Обновляет накопления скидки после оформления заказа.
    /// </summary>
    /// <param name="items">Список купленных товаров.</param>
    void Update(List<Item> items);
}