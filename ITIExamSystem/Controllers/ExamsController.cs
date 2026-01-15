using ITIExamSystem.Contracts;
using ITIExamSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITIExamSystem.Controllers
{
    [Route("api/")]
    [ApiController]
    public class ExamsController(IExamService examService) : ControllerBase
    {
        private readonly IExamService _examService = examService;
        /// <summary>
        /// Add Exam By Instructor
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        [HttpPost("Courses/Exams/Add")]

        [Authorize(Roles = "Instructor")]
        
        public async Task<IActionResult> CreateExamAsync([FromBody] GenerateExam request , CancellationToken cancellationToken)
        {
            var result = await _examService.CreateExamAsync(request, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); 
        }
        /// <summary>
        /// Save Exam Answers to specific student(when the student submits exam or the timer ends)
        /// </summary>
        /// <param name="StudentId"></param>
        /// <param name="ExamId"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        [HttpPost("Students/{StudentId}/Exams/{ExamId}")]
        [Authorize]
        public async Task<IActionResult> SaveExamAnswer([FromRoute] int StudentId , [FromRoute] int ExamId , [FromBody] ExamAnswerRequest request, CancellationToken cancellationToken)
        {
            var result = await _examService.saveExamAnswersAsync(StudentId, ExamId, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
        /// <summary>
        /// get course exams
        /// </summary>
        /// <param name="courseId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        [HttpGet("Courses/{CourseId}/Exams")]
        [Authorize]

        public async Task<IActionResult> getCourseExams([FromRoute] int courseId,CancellationToken cancellationToken)
        {
            var result = await _examService.getCourseExamsAsync(courseId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); 
        }
        /// <summary>
        /// get random exam for student
        /// </summary>
        /// <param name="courseId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        [HttpGet("Students/{StudentId}/Courses/{CourseId}/getRandomExam")]
        [Authorize(Roles ="Student")]

        public async Task<IActionResult> getRandomExam([FromRoute] int StudentId , [FromRoute] int courseId, CancellationToken cancellationToken)
        {
            var result = await _examService.getCourseExamAsync(StudentId , courseId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        /// <summary>
        /// Get Exam By Id
        /// </summary>
        /// <param name="ExamId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("Exams/{ExamId}/GetById")]
        [Authorize]

        public async Task<IActionResult> getExamByIdAsync([FromRoute] int ExamId, CancellationToken cancellationToken)
        {
            var result = await _examService.getExamByIdAsync(ExamId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); 
        }

        /// <summary>
        /// Get Student Exams (all student exams in all courses)
        /// </summary>
        /// <param name="StudentId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("Students/{StudentId}/Exams")]
        [Authorize]

        public async Task<IActionResult> getStudentExamsAsync([FromRoute] int StudentId , CancellationToken cancellationToken)
        {
            var result = await _examService.GetStudentExamsAsync(StudentId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); 
        }

        [HttpGet("Students/{StudentId}/Exams/{ExamID}/getExamDetails")]
        [Authorize]

        public async Task<IActionResult> getExamDetailsAsync([FromRoute] int StudentId , [FromRoute] int ExamId , CancellationToken cancellationToken)
        {
            var  result = await _examService.getStudentExamDetails(StudentId, ExamId , cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); 
        }
        /// <summary>
        /// Get Exam By Id(Instructor)
        /// </summary>
        /// <param name="ExamId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        [HttpGet("Exams/{ExamId}")]
        [Authorize]

        public async Task<IActionResult> getExamByIdAsyncV2([FromRoute] int ExamId , CancellationToken cancellationToken)
        {
            var result = await _examService.getExamByIdV2(ExamId , cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
       
    }
}
