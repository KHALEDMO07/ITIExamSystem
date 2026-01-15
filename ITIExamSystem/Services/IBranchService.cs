using ITIExamSystem.Contracts;

namespace ITIExamSystem.Services
{
    public interface IBranchService
    {
        Task<Result<IEnumerable<BranchResponse>>> getInstructorBranchesAsync(int instructorId, CancellationToken cancellationToken = default);
    }
}
