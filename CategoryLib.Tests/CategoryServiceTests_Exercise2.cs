using CategoryLib.Repositories;
using CategoryLib.Services;

namespace CategoryLib.Tests;

/// <summary>
/// Tests for Exercise 2: Get category IDs by level.
/// </summary>
public class CategoryServiceTests_Exercise2
{
    private readonly ICategoryService _service;

    public CategoryServiceTests_Exercise2()
    {
        var repository = new JsonCategoryRepository();
        _service = new CategoryService(repository);
    }

    [Fact]
    public async Task GetCategoryIdsByLevel_Level1_ReturnsRootCategories()
    {
        // Arrange
        const int level = 1;
        var expected = new[] { 100, 200 };

        // Act
        var result = await _service.GetCategoryIdsByLevelAsync(level);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategoryIdsByLevel_Level2_ReturnsChildCategories()
    {
        // Arrange
        const int level = 2;
        var expected = new[] { 101, 102, 201 };

        // Act
        var result = await _service.GetCategoryIdsByLevelAsync(level);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategoryIdsByLevel_Level3_ReturnsGrandchildCategories()
    {
        // Arrange
        const int level = 3;
        var expected = new[] { 103, 109, 202 };

        // Act
        var result = await _service.GetCategoryIdsByLevelAsync(level);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategoryIdsByLevel_Level4_ReturnsEmpty()
    {
        // Arrange
        const int level = 4;

        // Act
        var result = await _service.GetCategoryIdsByLevelAsync(level);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCategoryIdsByLevel_Level0_ReturnsEmpty()
    {
        // Arrange
        const int level = 0;

        // Act
        var result = await _service.GetCategoryIdsByLevelAsync(level);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCategoryIdsByLevel_NegativeLevel_ReturnsEmpty()
    {
        // Arrange
        const int level = -1;

        // Act
        var result = await _service.GetCategoryIdsByLevelAsync(level);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCategoryIdsByLevel_AllLevels_ReturnsSortedIds()
    {
        // Arrange & Act
        var level1 = await _service.GetCategoryIdsByLevelAsync(1);
        var level2 = await _service.GetCategoryIdsByLevelAsync(2);
        var level3 = await _service.GetCategoryIdsByLevelAsync(3);

        // Assert - verify all results are sorted ascending
        Assert.Equal(level1.OrderBy(x => x), level1);
        Assert.Equal(level2.OrderBy(x => x), level2);
        Assert.Equal(level3.OrderBy(x => x), level3);
    }
}
