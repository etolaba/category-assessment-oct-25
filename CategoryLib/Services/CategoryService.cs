using CategoryLib.Domain;
using CategoryLib.Repositories;

namespace CategoryLib.Services;

/// <summary>
/// Business logic for categories: keyword inheritance and level-based queries.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    // Memoization for levels: CategoryId -> Level (1-based).
    // Built once from the repository's lookup and reused afterwards.
    private Dictionary<int, int>? _levelMap;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<string> GetCategorySummaryAsync(int categoryId)
    {
        var lookup = await _repository.GetLookupAsync();
        if (!lookup.TryGetValue(categoryId, out var category) || category is null)
            throw new KeyNotFoundException($"Category with ID {categoryId} not found.");

        var keywords = GetInheritedKeywords(category, lookup);
        return $"ParentCategoryID={category.ParentId}, Name={category.Name}, Keywords={keywords}";
    }

    public async Task<IReadOnlyList<int>> GetCategoryIdsByLevelAsync(int level)
    {
        if (level < 1)
            return Array.Empty<int>();

        var lookup = await _repository.GetLookupAsync();
        EnsureLevelMapBuilt(lookup);

        var result = _levelMap!
            .Where(kvp => kvp.Value == level)
            .Select(kvp => kvp.Key)
            .OrderBy(id => id)
            .ToList();

        return result;
    }

    private static string GetInheritedKeywords(Category start, IReadOnlyDictionary<int, Category> categories)
    {
        var current = start;

        while (current is not null)
        {
            if (!string.IsNullOrWhiteSpace(current.Keywords))
                return current.Keywords;

            if (current.ParentId == -1)
                break;

            var parentId = current.ParentId;

            bool found = categories.TryGetValue(parentId, out Category? parent);
            if (!found || parent is null)
                throw new InvalidOperationException($"Category {start.Id} has missing parent {parentId}.");

            current = parent;
        }

        return string.Empty;
    }


    /// <summary>
    /// Builds the _levelMap once using the repository's lookup.
    /// </summary>
    private void EnsureLevelMapBuilt(IReadOnlyDictionary<int, Category> categoriesById)
    {
        if (_levelMap is not null)
            return;

        _levelMap = new Dictionary<int, int>(capacity: categoriesById.Count);
        var visiting = new HashSet<int>();

        foreach (var id in categoriesById.Keys)
        {
            ComputeLevel(id, categoriesById, _levelMap, visiting);
            visiting.Clear();
        }
    }

    private static int ComputeLevel(
        int id,
        IReadOnlyDictionary<int, Category> categoriesById,
        Dictionary<int, int> levelMap,
        HashSet<int> visitingPath)
    {
        if (levelMap.TryGetValue(id, out var cached))
            return cached;

        if (!visitingPath.Add(id))
            throw new InvalidOperationException($"Cycle detected involving category {id}.");

        if (!categoriesById.TryGetValue(id, out var cat) || cat is null)
            throw new InvalidOperationException($"Category {id} not found while computing levels.");

        int level;
        if (cat.ParentId == -1)
        {
            level = 1;
        }
        else
        {
            if (!categoriesById.TryGetValue(cat.ParentId, out var parent) || parent is null)
                throw new InvalidOperationException($"Category {id} references missing parent {cat.ParentId}.");

            var parentLevel = ComputeLevel(parent.Id, categoriesById, levelMap, visitingPath);
            level = parentLevel + 1;
        }

        levelMap[id] = level;
        visitingPath.Remove(id);
        return level;
    }
}
