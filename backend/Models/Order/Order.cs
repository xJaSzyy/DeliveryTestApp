namespace backend.Models.Order;

/// <summary>
/// Заказ
/// </summary>
public class Order
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Номер
    /// </summary>
    public string Number { get; set; } = null!;
    
    /// <summary>
    /// Идентификатор города отправителя
    /// </summary>
    public int SenderCityId { get; set; }
    
    /// <summary>
    /// Город отправителя
    /// </summary>
    public City.City SenderCity { get; set; } = null!;
    
    /// <summary>
    /// Адрес отправителя
    /// </summary>
    public string SenderAddress { get; set; } = null!;
    
    /// <summary>
    /// Идентификатор города получателя
    /// </summary>
    public int RecipientCityId { get; set; }
    
    /// <summary>
    /// Город получателя
    /// </summary>
    public City.City RecipientCity { get; set; } = null!;
    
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