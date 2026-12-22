using StudentMarks.Api.Models;

namespace StudentMarks.Api.Services;

public interface IStudentService
{
    Task<ServiceResult<StudentResponse>> GetAsync(
        int rollNumber);

    Task<StudentPage> SearchAsync(
        StudentQuery query);

    Task<ServiceResult<CreateStudentResponse>>
        CreateAsync(CreateStudentRequest request);

    Task<ServiceResult<StudentResponse>>
        UpdateDetailsAsync(
            int rollNumber,
            StudentDetailsRequest details);

    Task<ServiceResult<bool>> DeleteAsync(
        int rollNumber);

    Task<ServiceResult<StudentResponse>>
        UpdateMarksAsync(
            int rollNumber,
            UpdateMarksRequest marks,
            string changedBy);
}
