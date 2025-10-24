using CategoryLib.Domain;

namespace CategoryLib.Repositories;

/// <summary>
/// Repository interface for accessing category data.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>
    /// Retrieves all categories from the data source.
    /// </summary>
    Task<IReadOnlyList<Category>> GetAllAsync();

    /// <summary>
    /// Retrieves a category by its unique identifier.
    /// </summary>
    Task<Category?> GetByIdAsync(int id);

    /// <summary>
    /// Provides a fast, read-only lookup of categories by Id,
    /// </summary>
    Task<IReadOnlyDictionary<int, Category>> GetLookupAsync();
}
