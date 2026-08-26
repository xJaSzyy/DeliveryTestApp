namespace backend.Models.Order;

/// <summary>
/// Модель редактирования заказа
/// </summary>
public class OrderUpdateModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Город отправителя
    /// </summary>
    public int? SenderCityId { get; set; }
    
    /// <summary>
    /// Адрес отправителя
    /// </summary>
    public string? SenderAddress { get; set; } = null!;
    
    /// <summary>
    /// Город получателя
    /// </summary>
    public int? RecipientCityId { get; set; }
    
    /// <summary>
    /// Адрес получателя
    /// </summary>
    public string? RecipientAddress { get; set; } = null!;
    
    /// <summary>
    /// Вес груза
    /// </summary>
    public float? LoadWeight { get; set; }
    
    /// <summary>
    /// Дата забора груза 
    /// </summary>
    public DateTimeOffset? LoadPickupDate { get; set; }
}