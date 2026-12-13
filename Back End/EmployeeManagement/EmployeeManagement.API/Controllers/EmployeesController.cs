using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.API.Models;
using Microsoft.Data.SqlClient;

namespace EmployeeManagement.API.Controllers
{

    [ApiController]
    [Route("api/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public EmployeesController(ApplicationDbContext context) {
            _context = context; 
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employeeList = await _context.Employees
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    PhoneNumber = e.PhoneNumber,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.DepartmentName,
                    Position = e.Position,
                    DateJoined = e.DateJoined
                })
                .ToListAsync();

            return Ok(employeeList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employeeById = await _context.Employees
                .Where(e => e.EmployeeId == id)
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    PhoneNumber = e.PhoneNumber,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.DepartmentName,
                    Position = e.Position,
                    DateJoined = e.DateJoined
                })
                .FirstOrDefaultAsync();

            if (employeeById == null)
            {
                return NotFound();
            }

            return Ok(employeeById);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNewEmployee([FromBody] CreateEmployeeDto dto)
        {

            var departmentExists = await _context.Departments.AnyAsync(d => d.DepartmentId == dto.DepartmentId);
            if (!departmentExists)
            {
                return BadRequest(new
                {
                    message = "Invalid DepartmentId."
                });
            }


            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                DepartmentId = dto.DepartmentId,
                Position = dto.Position,
                PhoneNumber = dto.PhoneNumber,
                DateJoined = dto.DateJoined!.Value
            };

            _context.Employees.Add(employee);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlException
                      && (sqlException.Number == 2601 || sqlException.Number == 2627))
            {
                return Conflict(new
                {
                    message = "An employee with this email already exists."
                });
            }

            var departmentName = await _context.Departments
                .Where(d => d.DepartmentId == employee.DepartmentId)
                .Select(d => d.DepartmentName)
                .FirstAsync();

            var response = new EmployeeResponseDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                DepartmentId = employee.DepartmentId,
                DepartmentName = departmentName,
                Position = employee.Position,
                DateJoined = employee.DateJoined
            };

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.EmployeeId },
                response
            );
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee([FromRoute] int id, [FromBody]UpdateEmployeeDto dto)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee ==  null)
            {
                return NotFound();
            }

            var departmentExist = await _context.Departments.AnyAsync(d => d.DepartmentId == dto.DepartmentId);
            if (!departmentExist)
            {
                return BadRequest(new
                {
                    message = "Invalid DepartmentId."
                });
            }

            employee.FirstName = dto.FirstName; 
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.PhoneNumber = dto.PhoneNumber;
            employee.Position = dto.Position;
            employee.DepartmentId = dto.DepartmentId;
            employee.DateJoined = dto.DateJoined.GetValueOrDefault();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlException
                      && (sqlException.Number == 2601 || sqlException.Number == 2627))
            {
                return Conflict(new
                {
                    message = "An employee with this email already exists."
                });
            }

            var departmentName = await _context.Departments
            .Where(d => d.DepartmentId == employee.DepartmentId)
            .Select(d => d.DepartmentName)
            .FirstAsync();

            var response = new EmployeeResponseDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                DepartmentId = employee.DepartmentId,
                DepartmentName = departmentName,
                Position = employee.Position,
                DateJoined = employee.DateJoined
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee([FromRoute] int id) {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);

            if(employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}