using C__project.Models;

/// <summary>
/// Contract for the employee business logic layer.
/// </summary>
namespace C__project.Services;

public interface IEmployeeService
{
    /// <summary>Returns all employees ordered by last name.</summary>
    Task<List<Employee>> GetAllAsync();

    /// <summary>Returns a single employee by Id, or null if not found.</summary>
    Task<Employee?> GetByIdAsync(int id);

    /// <summary>Persists a new employee to the database.</summary>
    Task CreateAsync(Employee employee);

    /// <summary>Updates an existing employee record.</summary>
    Task UpdateAsync(Employee employee);

    /// <summary>Removes an employee by Id.</summary>
    Task DeleteAsync(int id);

    /// <summary>Returns true if an employee with the given Id exists.</summary>
    bool Exists(int id);
}