using ITIExamSystem.Contracts;

namespace ITIExamSystem.Services
{
    public interface ICourseService
    {
        Task<Result<IEnumerable<CourseResponse>>> getInstructorTrackCoursesPerBranchAsync(int instructorId, int branchId
            , int trackId, CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<CourseResponse>>> getInstructorCoursesAsync(int instructorId, CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<CourseResponse>>> getStudentCoursesAsync(int studentId, CancellationToken cancellationToken = default);

        Task<Result<CourseResponse>> getCourseByIdAsync(int courseId, CancellationToken cancellationToken = default);
    }
}
