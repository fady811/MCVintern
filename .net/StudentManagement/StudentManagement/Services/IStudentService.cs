using StudentManagement.Dtos;

namespace StudentManagement.Services
{
    public interface IStudentService
    {
        IEnumerable<StudentDetailsDto> GetAll();
        StudentDetailsDto? GetById(int id);
        StudentDetailsDto? Add(CreateStudentDto dto);        // null = department not found
        StudentDetailsDto? Update(int id, UpdateStudentDto dto); // null = not found / bad dept
        bool Delete(int id);
        IEnumerable<StudentDetailsDto> SearchByName(string name);
        IEnumerable<StudentDetailsDto> GetBetweenAges18And22();
    }
}
