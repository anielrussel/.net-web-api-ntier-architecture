using static NTierArchitecture.Models.DTO.EmployeeDto;


namespace NTierArchitecture.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto employeeDto);
        Task<List<EmployeeResponseDto>> GetAllEmployeesAsync();
        Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);
        Task<EmployeeResponseDto?> UpdateEmployeeAsync(EmployeeRequestDto employeeDto, int id);
        Task<EmployeeResponseDto?> DeleteEmployeeAsync(int id);
    }
}
