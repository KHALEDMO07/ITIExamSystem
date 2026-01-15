using ITIExamSystem.Contracts;

namespace ITIExamSystem.Services
{
    public interface ITrackService
    {
        Task<Result<IEnumerable<TrackResponse>>> getInstructorBranchTracks(int instructorId, int BranchId, CancellationToken cancellationToken);
    }
}
