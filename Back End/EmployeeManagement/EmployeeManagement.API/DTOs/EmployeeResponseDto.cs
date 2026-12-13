namespace EmployeeManagement.API.DTOs
{
    public class EmployeeResponseDto
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string? Position { get; set; }
        public DateTime DateJoined { get; set; }
    }
}
