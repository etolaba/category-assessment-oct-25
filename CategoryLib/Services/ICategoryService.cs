namespace CategoryLib.Services;

/// <summary>
/// Service interface for category-related business operations.
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Gets a formatted summary for a category with keyword inheritance.
    /// Format: "ParentCategoryID={parentId}, Name={name}, Keywords={keywords}"
    /// If the category has no keywords, inherits from the nearest ancestor with non-empty keywords.
    /// </summary>
    Task<string> GetCategorySummaryAsync(int categoryId);

    /// <summary>
    /// Gets all category IDs at a specific level in the hierarchy, sorted ascending.
    /// Level 1 contains root categories (ParentId = -1).
    /// Each subsequent level contains children of the previous level.
    /// </summary>
    Task<IReadOnlyList<int>> GetCategoryIdsByLevelAsync(int level);
}
