using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs
{
    public class UpdateEmployeeDto
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty; //nullable reference to prevents warning about required string properties not having an initial value

        [StringLength(100)]
        public string? LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty; //nullable reference to prevents warning about required string properties not having an initial value

        [Range(1, int.MaxValue)]
        public int DepartmentId { get; set; }

        [StringLength(100)]
        public string? Position { get; set; }

        [Required]
        public DateTime? DateJoined { get; set; }
    }
}
