using Microsoft.EntityFrameworkCore;

namespace StoredProcedureIntegration.Models
{
    public class EmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetHighSalaryEmployeesAsync()
        {
            try
            {
                return await _context.Employees
                    .FromSqlRaw("EXEC GetHighSalaryEmployees")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Log or handle exception
                throw new ApplicationException("Error fetching employees", ex);
            }
        }
    }
}
