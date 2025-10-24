# Category Assessment

## Overview
Solution for the **.NET Backend Engineer Coding Test**.  
Developed in **C# (.NET 8)** using **Visual Studio 2022**.  
Total time spent: **~90 minutes**.

The exercise implements a simple category hierarchy system capable of:
- Loading data from an embedded JSON file (simulating a database table).
- Retrieving category summaries with inherited keywords from parent categories.
- Listing category IDs by hierarchical level (root = level 1).

---

## Project Structure
```
CategoryAssessment/
 ├── CategoryLib/
 │    ├── Domain/
 │    │    └── Category.cs
 │    ├── Repositories/
 │    │    ├── ICategoryRepository.cs
 │    │    └── JsonCategoryRepository.cs
 │    ├── Services/
 │    │    ├── ICategoryService.cs
 │    │    └── CategoryService.cs
 │    └── categories.json
 │
 └── CategoryLib.Tests/
      ├── CategoryServiceTests_Exercise1.cs
      └── CategoryServiceTests_Exercise2.cs
```

---

## Highlights
- **Repository pattern** for clean separation between data access and business logic.
- **`JsonCategoryRepository`** loads data from an embedded JSON resource once and exposes a read-only lookup.
- **`CategoryService`**:
  - Handles keyword inheritance recursively.
  - Computes category levels once with memoization and cycle detection.
- **Unit tests** cover both exercises to validate correctness.

---

## How to Run
1. Open the solution in **Visual Studio 2022**.  
2. Ensure that `categories.json` has its **Build Action** set to `Embedded Resource`.
3. Build and run tests:
   ```bash
   dotnet build
   dotnet test
   ```
4. The tests (`CategoryLib.Tests`) validate both exercises end-to-end.

---

## Notes
- Focused on readability, correctness, and safe error handling.
- Chosen approach: pre-calculating category levels once for efficiency and simplicity.
- Designed to be self-contained — no external dependencies or databases.
