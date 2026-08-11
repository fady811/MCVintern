using StudentManagement.Dtos;

namespace StudentManagement.Services
{
    public interface IStudentService
    {
        IEnumerable<StudentDetailsDto> GetAll();
        StudentDetailsDto? GetById(int id);
        (StudentDetailsDto? result, string? error) Add(CreateStudentDto dto);
        (StudentDetailsDto? result, string? error) Update(int id, UpdateStudentDto dto);
        (bool success, string? error) Delete(int id);
        IEnumerable<StudentDetailsDto> SearchByText(string text);
        IEnumerable<StudentDetailsDto> GetBetweenAges18And22();
    }
}
