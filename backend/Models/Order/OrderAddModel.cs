namespace backend.Models.Order;

/// <summary>
/// Модель добавления заказа
/// </summary>
public class OrderAddModel
{
    /// <summary>
    /// Город отправителя
    /// </summary>
    public int SenderCityId { get; set; }
    
    /// <summary>
    /// Адрес отправителя
    /// </summary>
    public string SenderAddress { get; set; } = null!;
    
    /// <summary>
    /// Город получателя
    /// </summary>
    public int RecipientCityId { get; set; }
    
    /// <summary>
    /// Адрес получателя
    /// </summary>
    public string RecipientAddress { get; set; } = null!;
    
    /// <summary>
    /// Вес груза
    /// </summary>
    public float LoadWeight { get; set; }
    
    /// <summary>
    /// Дата забора груза 
    /// </summary>
    public DateTimeOffset LoadPickupDate { get; set; }
}