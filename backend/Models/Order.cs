namespace backend.Models;

public class Order
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Город отправителя
    /// </summary>
    public City SenderCity { get; set; } = null!;
    
    /// <summary>
    /// Адрес отправителя
    /// </summary>
    public string SenderAddress { get; set; } = null!;
    
    /// <summary>
    /// Город получателя
    /// </summary>
    public City RecipientCity { get; set; } = null!;
    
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