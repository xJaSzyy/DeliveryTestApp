namespace backend.Models.City;

/// <summary>
/// Город
/// </summary>
public class City
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = null!;
}