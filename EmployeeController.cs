using Microsoft.AspNetCore.Mvc;
using StoredProcedureIntegration.Models;

namespace StoredProcedureIntegration.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _employeeService;

        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<IActionResult> HighSalary()
        {
            var employees = await _employeeService.GetHighSalaryEmployeesAsync();
            return View(employees);
        }
    }
}
