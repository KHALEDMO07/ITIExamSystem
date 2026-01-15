using ITIExamSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITIExamSystem.Controllers
{
    [Route("api/")]
    [ApiController]
    public class CoursesController(ICourseService courseService) : ControllerBase
    {
        private readonly ICourseService _courseService = courseService;
        /// <summary>
        /// Get Courses Teached by instructor in specifc track
        /// </summary>
        /// <param name="InstructorId"></param>
        /// <param name="BranchId"></param>
        /// <param name="TrackId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("Instructors/{InstructorId}/Branches/{BranchId}/Tracks/{TrackId}")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> getTrackCoursesAsync([FromRoute] int InstructorId , [FromRoute] int BranchId , [FromRoute] int TrackId , CancellationToken cancellationToken)
        {
            var result = await _courseService.getInstructorTrackCoursesPerBranchAsync(InstructorId , BranchId , TrackId , cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); 
        }
        /// <summary>
        /// Get Instructor Courses
        /// </summary>
        /// <param name="InstructorId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("Instructors/{InstructorId}/Courses")]
        [Authorize]
        public async Task<IActionResult> getInstructorCoursesAsync([FromRoute] int InstructorId,CancellationToken cancellationToken) {
            var result = await _courseService.getInstructorCoursesAsync(InstructorId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
        /// <summary>
        /// get student courses
        /// </summary>
        /// <param name="StudentId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        [HttpGet("Students/{StudentId}/Courses")]
        [Authorize(Roles = "Student")]

        public async Task<IActionResult> getStudentCoursesAsync([FromRoute] int StudentId, CancellationToken cancellationToken)
        {
            var result = await _courseService.getStudentCoursesAsync(StudentId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
        /// <summary>
        /// Get Course By Id
        /// </summary>
        /// <param name="courseId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        [HttpGet("Courses/{CourseId}/GetById")]
        [Authorize]

        public async Task<IActionResult> getCourseByIdAsync([FromRoute] int courseId , CancellationToken cancellationToken)
        {
            var result = await _courseService.getCourseByIdAsync(courseId, cancellationToken);

            return  result.IsSuccess ? Ok(result.Value) : result.ToProblem() ;
        }
    }
}
