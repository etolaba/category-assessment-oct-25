using CategoryLib.Repositories;
using CategoryLib.Services;

namespace CategoryLib.Tests;

/// <summary>
/// Tests for Exercise 1: Category summary with keyword inheritance.
/// </summary>
public class CategoryServiceTests_Exercise1
{
    private readonly ICategoryService _service;

    public CategoryServiceTests_Exercise1()
    {
        var repository = new JsonCategoryRepository();
        _service = new CategoryService(repository);
    }

    [Fact]
    public async Task GetCategorySummary_Category201_InheritsKeywordsFromParent()
    {
        // Arrange
        const int categoryId = 201;
        const string expected = "ParentCategoryID=200, Name=Computer, Keywords=Teaching";

        // Act
        var result = await _service.GetCategorySummaryAsync(categoryId);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategorySummary_Category202_InheritsKeywordsFromGrandparent()
    {
        // Arrange
        const int categoryId = 202;
        const string expected = "ParentCategoryID=201, Name=Operating System, Keywords=Teaching";

        // Act
        var result = await _service.GetCategorySummaryAsync(categoryId);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategorySummary_Category100_HasOwnKeywords()
    {
        // Arrange
        const int categoryId = 100;
        const string expected = "ParentCategoryID=-1, Name=Root A, Keywords=RootKeywords";

        // Act
        var result = await _service.GetCategorySummaryAsync(categoryId);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategorySummary_Category200_HasOwnKeywords()
    {
        // Arrange
        const int categoryId = 200;
        const string expected = "ParentCategoryID=-1, Name=Root B, Keywords=Teaching";

        // Act
        var result = await _service.GetCategorySummaryAsync(categoryId);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategorySummary_Category101_InheritsFromParent()
    {
        // Arrange
        const int categoryId = 101;
        const string expected = "ParentCategoryID=100, Name=Child A1, Keywords=RootKeywords";

        // Act
        var result = await _service.GetCategorySummaryAsync(categoryId);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategorySummary_Category102_InheritsFromParent()
    {
        // Arrange
        const int categoryId = 102;
        const string expected = "ParentCategoryID=100, Name=Child A2, Keywords=RootKeywords";

        // Act
        var result = await _service.GetCategorySummaryAsync(categoryId);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategorySummary_Category103_InheritsFromAncestor()
    {
        // Arrange
        const int categoryId = 103;
        const string expected = "ParentCategoryID=101, Name=Grandchild A1.1, Keywords=RootKeywords";

        // Act
        var result = await _service.GetCategorySummaryAsync(categoryId);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetCategorySummary_NonExistentCategory_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistentId = 999;

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await _service.GetCategorySummaryAsync(nonExistentId));
    }
}
