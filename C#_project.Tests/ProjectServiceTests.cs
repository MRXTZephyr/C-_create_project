using C__project.Models;
using C__project.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

/// <summary>
/// Unit tests for ProjectService using an in-memory database.
/// </summary>
public class ProjectServiceTests
{
    // Helper: creates a fresh in-memory database context for each test
    private AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddProject()
    {
        using var ctx = CreateContext("CreateTest");
        var service = new ProjectService(ctx);

        var employee = new Employee { FirstName = "Ivan", LastName = "Petrov", Email = "ivan@test.com" };
        ctx.Employees.Add(employee);
        await ctx.SaveChangesAsync();

        var project = new Project
        {
            Name = "Test Project",
            CustomerCompany = "Acme",
            ExecutorCompany = "Corp",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Priority = 5,
            ManagerId = employee.Id
        };

        await service.CreateAsync(project, new[] { employee.Id });

        Assert.Equal(1, ctx.Projects.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCorrectProject()
    {
        using var ctx = CreateContext("GetByIdTest");
        var service = new ProjectService(ctx);

        var employee = new Employee { FirstName = "Anna", LastName = "Ivanova", Email = "anna@test.com" };
        ctx.Employees.Add(employee);
        await ctx.SaveChangesAsync();

        var project = new Project
        {
            Name = "Find Me",
            CustomerCompany = "X",
            ExecutorCompany = "Y",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(10),
            Priority = 3,
            ManagerId = employee.Id
        };
        await service.CreateAsync(project, Array.Empty<int>());

        var found = await service.GetByIdAsync(project.Id);

        Assert.NotNull(found);
        Assert.Equal("Find Me", found!.Name);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveProject()
    {
        using var ctx = CreateContext("DeleteTest");
        var service = new ProjectService(ctx);

        var employee = new Employee { FirstName = "Bob", LastName = "Smith", Email = "bob@test.com" };
        ctx.Employees.Add(employee);
        await ctx.SaveChangesAsync();

        var project = new Project
        {
            Name = "To Delete",
            CustomerCompany = "A",
            ExecutorCompany = "B",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(5),
            Priority = 1,
            ManagerId = employee.Id
        };
        await service.CreateAsync(project, Array.Empty<int>());

        await service.DeleteAsync(project.Id);

        Assert.Equal(0, ctx.Projects.Count());
    }

    [Fact]
    public async Task SearchEmployeesAsync_ShouldReturnMatchingEmployees()
    {
        using var ctx = CreateContext("SearchTest");
        var service = new ProjectService(ctx);

        ctx.Employees.AddRange(
            new Employee { FirstName = "Alice", LastName = "Wonder", Email = "alice@test.com" },
            new Employee { FirstName = "Bob", LastName = "Builder", Email = "bob@test.com" }
        );
        await ctx.SaveChangesAsync();

        var results = await service.SearchEmployeesAsync("Ali");

        Assert.Single(results);
        Assert.Equal("Alice", results[0].FirstName);
    }

    [Fact]
    public async Task UpdateAsync_ShouldChangeName()
    {
        using var ctx = CreateContext("UpdateTest");
        var service = new ProjectService(ctx);

        var employee = new Employee { FirstName = "Carl", LastName = "Test", Email = "carl@test.com" };
        ctx.Employees.Add(employee);
        await ctx.SaveChangesAsync();

        var project = new Project
        {
            Name = "Old Name",
            CustomerCompany = "C",
            ExecutorCompany = "D",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
            Priority = 2,
            ManagerId = employee.Id
        };
        await service.CreateAsync(project, Array.Empty<int>());

        project.Name = "New Name";
        await service.UpdateAsync(project, Array.Empty<int>());

        var updated = await service.GetByIdAsync(project.Id);
        Assert.Equal("New Name", updated!.Name);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProjects()
    {
        using var ctx = CreateContext("GetAllTest");
        var service = new ProjectService(ctx);

        var employee = new Employee { FirstName = "Eve", LastName = "Test", Email = "eve@test.com" };
        ctx.Employees.Add(employee);
        await ctx.SaveChangesAsync();

        for (int i = 1; i <= 3; i++)
        {
            await service.CreateAsync(new Project
            {
                Name = "Project " + i,
                CustomerCompany = "C",
                ExecutorCompany = "E",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(i),
                Priority = i,
                ManagerId = employee.Id
            }, Array.Empty<int>());
        }

        var all = await service.GetAllAsync();
        Assert.Equal(3, all.Count);
    }
}