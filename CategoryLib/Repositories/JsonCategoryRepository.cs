using System.Reflection;
using System.Text.Json;
using CategoryLib.Domain;

namespace CategoryLib.Repositories;

/// <summary>
/// Loads the embedded JSON file once in the constructor and keeps the data in memory.
/// Provides access to all categories as a list and by ID without additional processing cost.
/// </summary>
public class JsonCategoryRepository : ICategoryRepository
{
    private readonly List<Category> _allCategories;
    private readonly Dictionary<int, Category> _categoriesById;

    public JsonCategoryRepository()
    {
        _allCategories = LoadCategoriesFromEmbeddedJson();
        ValidateNoDuplicateIds(_allCategories);
        _categoriesById = _allCategories.ToDictionary(c => c.Id);
    }

    public Task<IReadOnlyList<Category>> GetAllAsync() =>
        Task.FromResult<IReadOnlyList<Category>>(_allCategories);

    public Task<Category?> GetByIdAsync(int id) =>
        Task.FromResult(_categoriesById.GetValueOrDefault(id));

    public Task<IReadOnlyDictionary<int, Category>> GetLookupAsync() =>
        Task.FromResult<IReadOnlyDictionary<int, Category>>(_categoriesById);

    // Helpers

    private static List<Category> LoadCategoriesFromEmbeddedJson()
    {
        var assembly = Assembly.GetExecutingAssembly();
        const string resourceName = "CategoryLib.categories.json";

        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            var available = string.Join(", ", assembly.GetManifestResourceNames());
            throw new InvalidOperationException(
                $"Embedded resource '{resourceName}' not found. Available: {available}");
        }

        var categories = JsonSerializer.Deserialize<List<Category>>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (categories is null)
            throw new InvalidOperationException("Failed to deserialize categories from JSON.");

        return categories;
    }

    private static void ValidateNoDuplicateIds(IReadOnlyList<Category> categories)
    {
        var duplicates = categories
            .GroupBy(c => c.Id)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicates.Count > 0)
            throw new InvalidOperationException(
                $"Duplicate category IDs found: {string.Join(", ", duplicates)}");
    }
}
