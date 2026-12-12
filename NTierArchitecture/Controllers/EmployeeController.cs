using Microsoft.AspNetCore.Mvc;
using NTierArchitecture.Application.Common.Models;
using NTierArchitecture.Application.Interfaces;
using static NTierArchitecture.Models.DTO.EmployeeDto;

namespace NTierArchitecture.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeRequestDto employeeDto)
        {
            var result = await _employeeService.CreateEmployeeAsync(employeeDto);

            var response = ApiResponse<EmployeeResponseDto>.SuccessResponse(
                result,
                "Employee created successfully",
                StatusCodes.Status201Created
            );

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var result = await _employeeService.GetAllEmployeesAsync();

            var response = ApiResponse<List<EmployeeResponseDto>>.SuccessResponse(
                result,
                "Employees retrieved successfully",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var result = await _employeeService.GetEmployeeByIdAsync(id);

            var response = ApiResponse<EmployeeResponseDto>.SuccessResponse(
                result,
                "Employee retrieved successfully",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(EmployeeRequestDto employeeDto, int id)
        {
            var result = await _employeeService.UpdateEmployeeAsync(employeeDto, id);

            var response = ApiResponse<EmployeeResponseDto>.SuccessResponse(
                result,
                "Employee updated successfully",
                StatusCodes.Status200OK
            );
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id);

            var response = ApiResponse<EmployeeResponseDto>.SuccessResponse(
               result,
               "Empoyee deleted successfully",
               StatusCodes.Status200OK);

            return Ok(response);
        }
    }
}
