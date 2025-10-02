using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTO;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private ProjectContext db;
        private readonly IMapper mapper;

        public DepartmentController(ProjectContext _db, IMapper _mapper)
        {
            db = _db;
            mapper = _mapper;
        }
        [Authorize]
        [HttpGet] //api/Department ,verp GET
        
        public IActionResult GetAllDepartments()
        {
            List<Department> depts = db.Departments.ToList();
            return Ok(depts);
        }

        [HttpGet("emps")] //api/Department/emps ,verp GET
        public IActionResult GetAllDepartmentsWithEmps()
        {
            List<Department> depts = db.Departments.Include(e => e.Employees).ToList();
            //List<DeptsWithEmpsDTO> DTOList = new List<DeptsWithEmpsDTO>();
            //foreach (Department dept in depts)
            //{
            //    DeptsWithEmpsDTO dto = new DeptsWithEmpsDTO();
            //    dto.DeptName = dept.Name;
            //    dto.empsCount = dept.Employees.Count();
            //    dto.Id = dept.id;
            //    DTOList.Add(dto);
            //}
            var dtoList = mapper.Map<List<DepartmentDto>>(depts);
            return Ok(dtoList);
        }

        [HttpGet] //api/Department/{id} ,verp GET
        [Route("{id:int}")]
        public IActionResult GetById(int id)
        {
            Department? dept = db.Departments.FirstOrDefault(d => d.id == id);
            return Ok(dept);
        }
        [HttpGet] //api/Department/{name} ,verp GET
        [Route("{name:alpha}")]
        public IActionResult GetByName(string name)
        {
            Department? dept = db.Departments.FirstOrDefault(d => d.Name == name);
            return Ok(dept);
        }
        [Authorize]
        [HttpPost()] //api/Department/p ,verp POST
        public IActionResult AddDepartment(Department d)
        {
            db.Departments.Add(d);
            db.SaveChanges();
            //return CreatedAtAction("GetById", new { id = d.id }, d);
            return Created("Added Successfuuly", d);
        }

        [HttpPut("{id}")] //api/department/{id}
        //[Route("{id}")]
        public IActionResult UpdateDepartment(int id, Department d)
        {
           Department? dept= db.Departments.Find(id);
            if (dept!=null)
            {
                dept.Name = d.Name;
                dept.ManagerName = d.ManagerName;
                db.SaveChanges();
                return Content("updated successfully");
            }  
            return NotFound();
        }
        [HttpDelete("{id:int}")]
        public IActionResult DeleteDepartment(int id)
        {
            Department? dept = db.Departments.Find(id);
            if (dept != null)
            {
                db.Departments.Remove(dept);
                db.SaveChanges();
                return NoContent();
            }
            return NotFound();
        }
    }
}
 