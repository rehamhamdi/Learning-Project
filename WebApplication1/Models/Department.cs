namespace WebApplication1.Models
{
    public class Department
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public string? ManagerName { get; set; }
        //Navigaton porperty
        public List<Employee>? Employees { get; set; }

    }
}
