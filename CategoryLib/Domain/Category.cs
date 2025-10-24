namespace CategoryLib.Domain;

/// <summary>
/// Represents a category in a hierarchical tree structure.
/// </summary>
public record Category
{
    /// <summary>
    /// Unique identifier for the category.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Parent category ID. -1 indicates a root-level category.
    /// </summary>
    public int ParentId { get; init; }

    /// <summary>
    /// Display name of the category.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Keywords associated with this category. May be null or empty.
    /// </summary>
    public string? Keywords { get; init; }
}
