using C__project.Models;
using C__project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles HTTP requests for employee management (CRUD).
/// </summary>
public class EmployeesController : Controller
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service)
    {
        _service = service;
    }

    // GET: /Employees
    public async Task<IActionResult> Index() =>
        View(await _service.GetAllAsync());

    // GET: /Employees/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var employee = await _service.GetByIdAsync(id.Value);
        return employee == null ? NotFound() : View(employee);
    }

    // GET: /Employees/Create
    public IActionResult Create() => View();

    // POST: /Employees/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("FirstName,LastName,MiddleName,Email")] Employee employee)
    {
        if (!ModelState.IsValid) return View(employee);
        await _service.CreateAsync(employee);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Employees/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var employee = await _service.GetByIdAsync(id.Value);
        return employee == null ? NotFound() : View(employee);
    }

    // POST: /Employees/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,FirstName,LastName,MiddleName,Email")] Employee employee)
    {
        if (id != employee.Id) return NotFound();
        if (!ModelState.IsValid) return View(employee);

        try
        {
            await _service.UpdateAsync(employee);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Return 404 if the record was deleted; otherwise re-throw
            if (!_service.Exists(employee.Id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Employees/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var employee = await _service.GetByIdAsync(id.Value);
        return employee == null ? NotFound() : View(employee);
    }

    // POST: /Employees/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}