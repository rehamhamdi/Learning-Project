using Microsoft.EntityFrameworkCore;
using WebApplication1.DTO;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ProjectContext _db;

        public EmployeeRepository(ProjectContext db)
        {
            _db = db;
        }
        public async Task AddEmployeeAsync(Employee employee)
        {
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            Employee? emp = await _db.Employees.FindAsync(id);
            if (emp != null)
            {
                _db.Employees.Remove(emp);
                await _db.SaveChangesAsync();
            }

        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _db.Employees.ToListAsync();
        }

        public async Task <Employee> GetEmployeeByIdAsync(int employeeId)
        {
          
             return await _db.Employees.FindAsync(employeeId);

        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _db.Employees.Update(employee);
            await _db.SaveChangesAsync();
        }
    }
}
