using ITIExamSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITIExamSystem.Controllers
{
    [Route("api/")]
    [ApiController]
    public class TracksController(ITrackService trackService) : ControllerBase
    {
        private readonly ITrackService _trackService = trackService;
        /// <summary>
        /// get instructor tracks per branch
        /// </summary>
        /// <param name="InstructorId"></param>
        /// <param name="BranchId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("Instructors/{InstructorId}/Branches/{BranchId}/Tracks")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> getInstructorTracksPerBranch([FromRoute] int InstructorId , [FromRoute] int BranchId , CancellationToken cancellationToken)
        {
            var result = await _trackService.getInstructorBranchTracks(InstructorId, BranchId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
