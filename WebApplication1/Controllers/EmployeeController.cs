using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApplication1.DTO;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly IMapper _mapper;

        public EmployeeController( IEmployeeService service ,IMapper mapper)
        {
            _service = service;
            _mapper=mapper;
        }

        [HttpGet] //api/Employee
        public async Task<ActionResult<Employee>> getAllEmployees()
        {
           List<Employee>  emps= await _service.GetAllEmployees();
            return Ok(emps);
        }
        [HttpGet("{id}")]//api/Employee/{id}
        public async Task<ActionResult<Employee>> getEmployeeById(int id)
        {
           var emp=await _service.GetEmployeeById(id);
            if(emp != null)
            {
                var empForClient= _mapper.Map<EmployeeDto>(emp);
                return Ok(empForClient);
            }

            return NotFound();
        }

        [Authorize(Roles ="admin")]
        [HttpPost]
        public async Task< ActionResult<Employee>> addEmployee(Employee newEmp)
        {
            await _service.AddEmployee(newEmp);
            return Created("Added Successfully",newEmp);
        }


        [HttpPut("{id}")] 

        public async Task< ActionResult> updateEmployee(int id,EmployeeDto Updatedemp)
        {

            try
            {
                await _service.UpdateEmployee(id,Updatedemp);
                return Ok("Employee Updated Successfully");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> deleteEmployee(int id)
        {
           await _service.DeleteEmployee(id);
           return Ok("Deleted Successfully");
        }

    }
}
