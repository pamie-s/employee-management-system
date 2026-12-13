namespace EmployeeManagement.API.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string FirstName { get; set; } = string.Empty; //nullable reference to prevents warning about required string properties not having an initial value
        public string? LastName { get; set; }
        public string? Email { get; set; }

        public string PhoneNumber { get; set; } = string.Empty; //nullable reference to prevents warning about required string properties not having an initial value

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public string? Position { get; set; }
        public DateTime DateJoined { get; set; }
    }
}
