namespace backend.Models.City;

/// <summary>
/// Модель редактирования города
/// </summary>
public class CityUpdateModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Название
    /// </summary>
    public string? Name { get; set; }
}