namespace NTierArchitecture.Models.DTO
{
    public class EmployeeDto
    {
        public class EmployeeRequestDto
        {
            public int Id { get; set; }
            public string FirstName { get; set; } = string.Empty;
            public string MiddleName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public DateTime BirthDate { get; set; }
            public string BirthPlace { get; set; } = string.Empty;
            public string Gender { get; set; } = string.Empty;
        }

        public class EmployeeResponseDto
        {
            public int Id { get; set; }
            public string FirstName { get; set; } = string.Empty;
            public string MiddleName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public DateTime BirthDate { get; set; }
            public string BirthPlace { get; set; } = string.Empty;
            public string Gender { get; set; } = string.Empty;
        }
    }
}
