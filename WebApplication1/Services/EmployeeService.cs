using WebApplication1.DTO;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo=repo;
        }

        public async Task AddEmployee(Employee employee)
        {
           await _repo.AddEmployeeAsync(employee);
        }

        public async Task DeleteEmployee(int id)
        {
            await _repo.DeleteEmployeeAsync(id);
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _repo.GetAllEmployeesAsync();        }

        public async Task<Employee?> GetEmployeeById(int id)
        {
            return await _repo.GetEmployeeByIdAsync(id);
        }

        public async Task UpdateEmployee(int id, EmployeeDto Updatedemp)
        {
            var emp = await _repo.GetEmployeeByIdAsync(id);
            if (emp == null) throw new KeyNotFoundException($"Employee with ID {id} not found.");

            if (Updatedemp.FullName != null) emp.FullName = Updatedemp.FullName;
            if (Updatedemp.JobTitle != null) emp.JobTitle = Updatedemp.JobTitle;
            if (Updatedemp.DepartmentId.HasValue) emp.DepartmentId = Updatedemp.DepartmentId.Value;
            await _repo.UpdateEmployeeAsync(emp);
            

        }
    }
}
