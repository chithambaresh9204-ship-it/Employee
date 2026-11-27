
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Data;
using EmployeeManagement.Models.Entity;

namespace EmployeeManagement.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        // Constructor Injection
        public EmployeesController(ApplicationDbContext context)
        {
            dbcontext = context;
        }

        // 1. CREATE - Display Add Employee form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 2. CREATE - Save employee
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.Id = Guid.NewGuid();

                dbcontext.Employees.Add(employee);

                await dbcontext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        // 3. READ - Display all employees
        public async Task<IActionResult> Index()
        {
            var employees = await dbcontext.Employees.ToListAsync();

            return View(employees);
        }

        // 4. DELETE - Delete employee
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var employee = await dbcontext.Employees.FindAsync(id);

            if (employee != null)
            {
                dbcontext.Employees.Remove(employee);
                await dbcontext.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // 5. UPDATE - Display Edit form
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var employee = await dbcontext.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // 6. UPDATE - Save edited employee
        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, Employee employee)
        {
            if (id != employee.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                dbcontext.Employees.Update(employee);

                await dbcontext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }
    }
}
