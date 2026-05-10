using C__project.Models;
using Microsoft.EntityFrameworkCore;
namespace C__project.Services;
/// <summary>
/// Service implementing business logic for employee operations.
/// </summary>
public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Returns all employees ordered by last name.</summary>
    public async Task<List<Employee>> GetAllAsync()
    {
        return await _context.Employees
            .OrderBy(e => e.LastName)
            .ToListAsync();
    }

    /// <summary>Returns one employee by Id, or null if not found.</summary>
    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    /// <summary>Adds a new employee to the database.</summary>
    public async Task CreateAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
    }

    /// <summary>Updates an existing employee record.</summary>
    public async Task UpdateAsync(Employee employee)
    {
        _context.Update(employee);
        await _context.SaveChangesAsync();
    }

    /// <summary>Deletes an employee if found.</summary>
    public async Task DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee != null)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>Returns true if an employee with the given Id exists.</summary>
    public bool Exists(int id)
    {
        return _context.Employees.Any(e => e.Id == id);
    }
}   