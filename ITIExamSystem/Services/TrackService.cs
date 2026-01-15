using ITIExamSystem.Contracts;
using ITIExamSystem.Data.ApplicationDbContext;
using ITIExamSystem.Errors;
using System.Security.Policy;

namespace ITIExamSystem.Services
{
    public class TrackService(ApplicationDbContext db):ITrackService
    {
        private readonly ApplicationDbContext _db = db;

        public async Task<Result<IEnumerable<TrackResponse>>> getInstructorBranchTracks(int instructorId , int BranchId , CancellationToken cancellationToken = default)
        {
            var instructorExist = await _db.Instructors.AnyAsync(x => x.Id == instructorId);

            if (!instructorExist)
                return Result.Failure<IEnumerable<TrackResponse>>(UserErrors.UserNotFound);

            var branchExist = await _db.Branches.AnyAsync(x => x.Id == BranchId);

            if(!branchExist)
                return Result.Failure<IEnumerable<TrackResponse>>(BranchErrors.BranchNotFound);

            var response = await _db.InstructorCourses
                .Where(x=> x.BranchId == BranchId && x.InstructorId == instructorId && !x.IsDeleted)
                .Select(x => new TrackResponse
                {
                    Id  = x.TrackId,
                    TrackName = x.BranchTrack.Track.TrackName
                })
                .ToListAsync();

            return Result.Success<IEnumerable<TrackResponse>>(response);
        } 
    }
}
