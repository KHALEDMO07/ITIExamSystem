using ITIExamSystem.Contracts;
using ITIExamSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITIExamSystem.Controllers
{
    [Route("api/")]
    [ApiController]
    public class BranchesController(IBranchService branchService) : ControllerBase
    {
        private readonly IBranchService _branchService = branchService;
        /// <summary>
        /// Get Instructor Branches
        /// </summary>
        /// <param name="InstructorId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("Instructors/{InstructorId}/Branches")]
        [Authorize(Roles = "Instructor")]

        public async Task<IActionResult> getInstructorBranchesAsync([FromRoute] int InstructorId , CancellationToken cancellationToken)
        {
            var result = await _branchService.getInstructorBranchesAsync(InstructorId , cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
