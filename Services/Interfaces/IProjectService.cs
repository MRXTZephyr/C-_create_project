using C__project.Models;

namespace C__project.Services;

public interface IProjectService
{
    Task<List<Project>> GetAllAsync();
    Task<Project?> GetByIdAsync(int id);
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<List<Employee>> SearchEmployeesAsync(string term);

    Task CreateAsync(Project project, int[] employees);
    Task UpdateAsync(Project project, int[] employees);
    Task DeleteAsync(int id);
}