using AutoMapper;
using WebApplication1.DTO;
using WebApplication1.Models;

namespace WebApplication1.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Department,DepartmentDto>();
            CreateMap<Employee, EmployeeDto>();
        }

    }
}
