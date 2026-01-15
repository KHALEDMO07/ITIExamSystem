using ITIExamSystem.Contracts;
using ITIExamSystem.Data.ApplicationDbContext;
using ITIExamSystem.Errors;

namespace ITIExamSystem.Services
{
    public class BranchService(ApplicationDbContext db):IBranchService
    {
        private readonly ApplicationDbContext _db = db;

        public async Task<Result<IEnumerable<BranchResponse>>> getInstructorBranchesAsync(int instructorId, CancellationToken cancellationToken = default)
        {
            var instructorExist = await _db.Instructors.AnyAsync(x => x.Id == instructorId);

            if (!instructorExist)
                return Result.Failure<IEnumerable<BranchResponse>>(UserErrors.UserNotFound);

            var response = await _db.BranchTrackInstructors
                 .Where(x => x.InstructorId == instructorId && !x.IsDeleted)
                 .Select(g => new BranchResponse
                 {
                     Id = g.BranchId,
                     BranchName = g.Branch.BranchName,
                     Location = g.Branch.Location
                 })
                 .Distinct()
                  .AsNoTracking()
                 .ToListAsync();
          //  Console.WriteLine("List len : " + response.Count);
            return Result.Success<IEnumerable<BranchResponse>>(response);
        }
    }
}
