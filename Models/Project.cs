using System.ComponentModel.DataAnnotations;

namespace C__project.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Project Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Customer Company")]
    public string CustomerCompany { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Executor Company")]
    public string ExecutorCompany { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; }

    [Required]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; }

    [Required]
    [Range(1, 10, ErrorMessage = "Priority must be between 1 and 10.")]
    public int Priority { get; set; }

    // Foreign key to the project manager (one of the employees)
    public int ManagerId { get; set; }

    // Navigation property — the manager
    public Employee? Manager { get; set; }

    // Navigation property — all employees assigned to this project
    public ICollection<ProjectEmployee> ProjectEmployees { get; set; }
        = new List<ProjectEmployee>();
}