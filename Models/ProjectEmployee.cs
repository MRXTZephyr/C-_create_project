namespace C__project.Models;

/// <summary>
/// Join table for the many-to-many relationship between Project and Employee.
/// </summary>
public class ProjectEmployee
{
    public int ProjectId { get; set; }

    // Navigation property — the related project
    public Project Project { get; set; } = null!;

    public int EmployeeId { get; set; }

    // Navigation property — the related employee
    public Employee Employee { get; set; } = null!;
}