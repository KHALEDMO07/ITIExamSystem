using ITIExamSystem.Contracts;

namespace ITIExamSystem.Services
{
    public interface IExamService
    {
        Task<Result<bool>> CreateExamAsync(GenerateExam request, CancellationToken cancellationToken=default);

        Task<Result<IEnumerable<ExamResponse>>> getCourseExamsAsync(int courseId, CancellationToken cancellationToken = default);

        Task<Result<ExamResponse>> getCourseExamAsync(int StudentId , int courseId, CancellationToken cancellationToken = default);

        Task<Result<bool>> saveExamAnswersAsync(int studentId, int examId, ExamAnswerRequest examAnswerRequest, CancellationToken cancellationToken = default);

         Task<Result<ExamResponseV2>> getExamByIdAsync(int examId, CancellationToken cancellationToken = default);

         Task<Result<ExamResponse>> getExamByIdV2(int examId, CancellationToken cancellationToken = default);
         Task<Result<IEnumerable<ExamResponseV2>>> GetStudentExamsAsync(int studentId, CancellationToken cancellationToken = default);
         Task<Result<StudentExamDetails>> getStudentExamDetails(int examId, int StudentId, CancellationToken cancellationToken = default);
    }
}
