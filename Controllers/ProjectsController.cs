using C__project.Models;
using C__project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Handles HTTP requests for project management (CRUD, filtering, employee search).
/// </summary>
public class ProjectsController : Controller
{
    private readonly IProjectService _service;

    public ProjectsController(IProjectService service)
    {
        _service = service;
    }

    // GET: /Projects — supports filtering by name, priority, date range and sorting
    public async Task<IActionResult> Index(
        string? search,
        int? priority,
        DateTime? startDateFrom,
        DateTime? startDateTo,
        string? sortOrder)
    {
        var projects = await _service.GetAllAsync();

        // Filter by project name (case-insensitive partial match)
        if (!string.IsNullOrEmpty(search))
            projects = projects
                .Where(p => p.Name!.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();

        // Filter by exact priority value
        if (priority.HasValue)
            projects = projects.Where(p => p.Priority == priority.Value).ToList();

        // Filter by start date range
        if (startDateFrom.HasValue)
            projects = projects.Where(p => p.StartDate >= startDateFrom.Value).ToList();

        if (startDateTo.HasValue)
            projects = projects.Where(p => p.StartDate <= startDateTo.Value).ToList();

        // Sort by selected field
        projects = sortOrder switch
        {
            "name_desc" => projects.OrderByDescending(p => p.Name).ToList(),
            "priority_asc" => projects.OrderBy(p => p.Priority).ToList(),
            "priority_desc" => projects.OrderByDescending(p => p.Priority).ToList(),
            "startDate_asc" => projects.OrderBy(p => p.StartDate).ToList(),
            "startDate_desc" => projects.OrderByDescending(p => p.StartDate).ToList(),
            _ => projects.OrderBy(p => p.Name).ToList()
        };

        return View(projects);
    }

    // GET: /Projects/Create
    public IActionResult Create() => View();

    // POST: /Projects/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Project project,
        int[]? selectedEmployees,
        List<IFormFile>? files)
    {
        // Business rule: end date must not be before start date
        if (project.EndDate < project.StartDate)
            ModelState.AddModelError("EndDate", "End date cannot be earlier than start date.");

        if (!ModelState.IsValid)
            return View(project);

        // Save uploaded files with unique names to avoid filename collisions
        if (files != null && files.Count > 0)
        {
            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            Directory.CreateDirectory(uploadsFolder);

            foreach (var file in files.Where(f => f.Length > 0))
            {
                var uniqueName = Guid.NewGuid().ToString("N") + "_" + file.FileName;
                var fullPath = Path.Combine(uploadsFolder, uniqueName);

                await using var stream = new FileStream(fullPath, FileMode.Create);
                await file.CopyToAsync(stream);
            }
        }

        await _service.CreateAsync(project, selectedEmployees ?? Array.Empty<int>());
        return RedirectToAction(nameof(Index));
    }

    // GET: /Projects/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var project = await _service.GetByIdAsync(id.Value);
        if (project == null) return NotFound();

        var employees = await _service.GetAllEmployeesAsync();

        ViewBag.Managers = new SelectList(
            employees.Select(e => new
            {
                e.Id,
                FullName = e.FirstName + " " + e.LastName
            }),
            "Id", "FullName", project.ManagerId);

        ViewBag.SelectedEmployees = project.ProjectEmployees
            .Select(pe => new
            {
                id = pe.EmployeeId,
                name = pe.Employee.FirstName + " " + pe.Employee.LastName
            }).ToList();

        return View(project);
    }

    // POST: /Projects/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, Project project, int[]? selectedEmployees)
    {
        if (id == null || id != project.Id) return NotFound();

        if (project.EndDate < project.StartDate)
            ModelState.AddModelError("EndDate", "End date cannot be earlier than start date.");

        if (!ModelState.IsValid) return View(project);

        await _service.UpdateAsync(project, selectedEmployees ?? Array.Empty<int>());
        return RedirectToAction(nameof(Index));
    }

    // GET: /Projects/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var project = await _service.GetByIdAsync(id.Value);
        return project == null ? NotFound() : View(project);
    }

    // GET: /Projects/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var project = await _service.GetByIdAsync(id.Value);
        return project == null ? NotFound() : View(project);
    }

    // POST: /Projects/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null) return NotFound();
        await _service.DeleteAsync(id.Value);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Projects/SearchEmployees?term=john
    // AJAX endpoint — returns matching employees as JSON
    [HttpGet]
    public async Task<IActionResult> SearchEmployees(string term)
    {
        var employees = await _service.SearchEmployeesAsync(term);
        return Json(employees.Select(e => new
        {
            id = e.Id,
            text = e.FirstName + " " + e.LastName
        }));
    }
}