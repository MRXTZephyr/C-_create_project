using C__project.Models;
using Microsoft.EntityFrameworkCore;
namespace C__project.Services;

/// <summary>
/// Service implementing business logic for project operations.
/// </summary>
public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Returns all projects with their manager and assigned employees.
    /// </summary>
    public async Task<List<Project>> GetAllAsync()
    {
        return await _context.Projects
            .Include(p => p.Manager)
            .Include(p => p.ProjectEmployees)
                .ThenInclude(pe => pe.Employee)
            .ToListAsync();
    }

    /// <summary>
    /// Returns a single project by ID, including related data.
    /// </summary>
    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects
            .Include(p => p.Manager)
            .Include(p => p.ProjectEmployees)
                .ThenInclude(pe => pe.Employee)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    /// <summary>
    /// Creates a new project and assigns the given employees to it.
    /// </summary>
    public async Task CreateAsync(Project project, int[] employees)
    {
        // 1. Save the project first so EF generates the Id
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        // 2. Add employee assignments using the generated project Id
        if (employees != null && employees.Length > 0)
        {
            foreach (var empId in employees)
            {
                _context.ProjectEmployees.Add(new ProjectEmployee
                {
                    ProjectId = project.Id,
                    EmployeeId = empId
                });
            }

            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Returns all employees (used for dropdown lists).
    /// </summary>
    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _context.Employees.ToListAsync();
    }

    /// <summary>
    /// Searches employees by first or last name (case-insensitive partial match).
    /// </summary>
    public async Task<List<Employee>> SearchEmployeesAsync(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return new List<Employee>();

        return await _context.Employees
            .Where(e => e.FirstName.Contains(term) || e.LastName.Contains(term))
            .ToListAsync();
    }

    /// <summary>
    /// Updates an existing project's fields and reassigns employees.
    /// </summary>
    public async Task UpdateAsync(Project project, int[] employees)
    {
        // 1. Load the existing project together with its current employee assignments
        var existingProject = await _context.Projects
            .Include(p => p.ProjectEmployees)
            .FirstOrDefaultAsync(p => p.Id == project.Id);

        if (existingProject == null)
            return;

        // 2. Update scalar fields
        existingProject.Name = project.Name;
        existingProject.CustomerCompany = project.CustomerCompany;
        existingProject.ExecutorCompany = project.ExecutorCompany;
        existingProject.StartDate = project.StartDate;
        existingProject.EndDate = project.EndDate;
        existingProject.Priority = project.Priority;
        existingProject.ManagerId = project.ManagerId;

        // 3. Remove old employee assignments
        _context.ProjectEmployees.RemoveRange(existingProject.ProjectEmployees);

        // 4. Add new employee assignments
        if (employees != null)
        {
            foreach (var empId in employees)
            {
                _context.ProjectEmployees.Add(new ProjectEmployee
                {
                    ProjectId = project.Id,
                    EmployeeId = empId
                });
            }
        }

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes a project by ID.
    /// </summary>
    public async Task DeleteAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project != null)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }
}