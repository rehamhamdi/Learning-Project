namespace WebApplication1.DTO
{
    public class DepartmentDto
    {
        //public int Id { get; set; }
        //public string DeptName { get; set; }

        //public int empsCount { get; set; }

        public int Id { get; set; }
        public string Name { get; set; }
        public List<EmployeeDto>? Employees { get; set; }

    }
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }

        public string? JobTitle { get; set; }

        public int? DepartmentId { get; set; }
    }
}
