using AutoMapper;
using ITIExamSystem.Contracts;
using ITIExamSystem.Data.ApplicationDbContext;
using ITIExamSystem.Data.Models;
using ITIExamSystem.Errors;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Threading;

namespace ITIExamSystem.Services
{
    public class ExamService(ApplicationDbContext db , IMapper mapper) : IExamService
    {
        private readonly ApplicationDbContext _db = db;
        private readonly IMapper _mapper = mapper;

        public async Task<Result<bool>> CreateExamAsync(GenerateExam request, CancellationToken cancellationToken = default)
        {
            var course = await _db.Courses.FirstOrDefaultAsync(x => x.CourseName == request.CourseName);

            int courseId = course!.Id; 


            try
            {
                var result = await _db.Database.ExecuteSqlRawAsync(
                            "EXEC sp_examgen @subjName, @noTF, @noMCQ",
                            new SqlParameter("@subjName", request.CourseName),
                            new SqlParameter("@noTF", request.numOfTF),
                            new SqlParameter("@noMCQ", request.numOfMCQ));

                return Result.Success(true);
            }
            catch (Exception ex)
            {
                return Result.Failure<bool>(ExamErrors.ExamAddingError);
            }
        }
        public async Task<Result<IEnumerable<ExamResponse>>> getCourseExamsAsync(int courseId, CancellationToken cancellationToken = default)
        {
            var isCourseExist = await _db.Courses.AnyAsync(x => x.Id == courseId, cancellationToken);

            if (!isCourseExist)
                return Result.Failure<IEnumerable<ExamResponse>>(CourseErrors.CourseNotFound);

            var exams = await _db.Exams
                  .Where(x => x.CourseId == courseId)
                  .ToListAsync(cancellationToken);

            var response = new List<ExamResponse>();

            foreach (var exam in exams)
            {
                var res = new ExamResponse
                {
                    ExamId = exam.Id,
                    TotalGrade = exam.TotalGrade,
                    _questions = await _db.ExamQuestions
                    .Where(x => x.ExamId == exam.Id)
                    .Select(x => new QuestionResponseV1
                    {
                        QuestionId = x.QuestionId,
                        Content = x.Question.Content,
                        Grade = x.Question.Grade,
                        QuestionType = x.Question.QuestionType,
                        _choices = _db.QuestionChoices
                        .Where(q => q.QuestionId == x.QuestionId)
                        .Select(qc => new ChoiceResponse
                        {
                            ChoiceId = qc.ChoiceId,
                            ChoiceContent = qc.Choice.Content
                        }).ToList()
                    }).ToListAsync()
                };

                response.Add(res);
            }

            return Result.Success<IEnumerable<ExamResponse>>(response);
        }

        public async Task<Result<ExamResponse>> getCourseExamAsync(int StudentId , int courseId, CancellationToken cancellationToken = default)
        {
            var isCourseExist = await _db.Courses
                .AnyAsync(x => x.Id == courseId, cancellationToken);

            if (!isCourseExist)
                return Result.Failure<ExamResponse>(CourseErrors.CourseNotFound);

            var isStudentTakeExamInThisCourseBefore = await _db.StudentAnswers.AnyAsync(x => x.StudentId == StudentId && x.Exam.CourseId == courseId);

            if (isStudentTakeExamInThisCourseBefore)
                return Result.Failure<ExamResponse>(CourseErrors.studentTookExamInThisCourseBeofore);

            var exam = await _db.Exams
                .Where(x => x.CourseId == courseId)
                .OrderBy(x => Guid.NewGuid())
                .FirstOrDefaultAsync(cancellationToken);

            if (exam == null)
                return Result.Failure<ExamResponse>(ExamErrors.ExamNotFound);

            var response = new ExamResponse
            {
                ExamId = exam.Id,
                TotalGrade = exam.TotalGrade,
                _questions = await _db.ExamQuestions
                    .Where(x => x.ExamId == exam.Id)
                    .Select(x => new QuestionResponseV1
                    {
                        QuestionId = x.QuestionId,
                        Content = x.Question.Content,
                        Grade = x.Question.Grade,
                        QuestionType = x.Question.QuestionType,
                        _choices = _db.QuestionChoices
                            .Where(q => q.QuestionId == x.QuestionId)
                            .Select(qc => new ChoiceResponse
                            {
                                ChoiceId = qc.ChoiceId,
                                ChoiceContent = qc.Choice.Content
                            })
                            .ToList()
                    })
                    .ToListAsync(cancellationToken)
            };

            return Result.Success(response);
        }

        private static DataTable CreateAnswersDataTable(List<QuestionAnswer> answers)
        {
            var table = new DataTable();
            table.Columns.Add("examQuestionId", typeof(int));
            table.Columns.Add("choiceAnswerId", typeof(int));

            foreach (var ans in answers)
            {
                table.Rows.Add(ans.ExamQuestionId, ans.ChoiceAnswerId);
            }

            return table;
        }
        public async Task<Result<bool>> saveExamAnswersAsync(int studentId , int examId , ExamAnswerRequest examAnswerRequest, CancellationToken cancellationToken)


        {
            bool isStudentExist = await _db.Students.AnyAsync(x => x.Id == studentId);

            if (!isStudentExist)
            {
                return Result.Failure<bool>(UserErrors.UserNotFound);
            }

            bool isExamExist = await _db.Exams.AnyAsync(x => x.Id == examId);

            if (!isExamExist)
            {
                return Result.Failure<bool>(ExamErrors.ExamNotFound);
            }

            bool isStudentExamExist = await _db.StudentExams.AnyAsync(x => x.StudentId == studentId && x.ExamId == examId , cancellationToken);

            if (isStudentExamExist)
                return Result.Failure<bool>(ExamErrors.StudentExamConflict);
            
            try
            {
                var answersTable = CreateAnswersDataTable(examAnswerRequest.questionAnswers);
                var username = await _db.Users.Where(x => x.Id == studentId && !x.IsDeleted).Select(x => x.Username).FirstOrDefaultAsync(cancellationToken);
                var usernameParam = new SqlParameter("@st_username", username);
                var examParam = new SqlParameter("@examno", examId);
                var answersParam = new SqlParameter("@answers", answersTable)
                {
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "answersTB"
                };
                //Save Student Answers

                await _db.Database.ExecuteSqlRawAsync(
                    "EXEC sp_SaveExamAns @st_username, @examno, @answers",
                    new[] { usernameParam, examParam, answersParam },
                    cancellationToken
                );

                //Correct The Exam 
                await _db.Database.ExecuteSqlRawAsync(
                  "EXEC sp_correctExam @st_username, @examno",
                  new[] { usernameParam, examParam },
                  cancellationToken
              );

                return Result.Success(true);
            }
            catch (Exception ex)
            {
                return Result.Failure<bool>(ExamErrors.ExamAnswerSavingError);
            }

        }

        public async Task<Result<ExamResponseV2>>getExamByIdAsync(int examId , CancellationToken cancellationToken = default)
        {
            var exam = await _db.Exams.Include(x=>x.Course).FirstOrDefaultAsync(x=>x.Id==examId, cancellationToken);

            if (exam == null)
                return Result.Failure<ExamResponseV2>(ExamErrors.ExamNotFound);

            var response = new ExamResponseV2
            {
                ExamId = examId,
                CourseId = exam.CourseId,
                CourseName = exam.Course.CourseName,
                TotalGrade = exam.TotalGrade,
            }; 

            return Result.Success(response);
        }

        public async Task<Result<IEnumerable<ExamResponseV2>>>GetStudentExamsAsync(int studentId , CancellationToken cancellationToken = default)
        {
            var student = await _db.Students.AnyAsync(x => x.Id == studentId, cancellationToken); 

            if(!student)
                return Result.Failure< IEnumerable<ExamResponseV2 >> (UserErrors.UserNotFound);


            var response = await _db.StudentExams
                .Where(x => x.StudentId == studentId && !x.IsDeleted)
                .Select(x => new ExamResponseV2
                {
                    ExamId = x.ExamId,
                    CourseId = x.Exam.CourseId, 
                    CourseName = x.Exam.Course.CourseName,
                    TotalGrade = x.Exam.TotalGrade
                })
                .ToListAsync(cancellationToken); 


               return Result.Success<IEnumerable<ExamResponseV2>>(response);
                
        }

        public async Task<Result<StudentExamDetails>> getStudentExamDetails(int StudentId , int examId  , CancellationToken cancellationToken = default)
        {
            var isStudentExist = await _db.Users.AnyAsync(x => x.Id == StudentId, cancellationToken);

            if (!isStudentExist)
                return Result.Failure<StudentExamDetails>(UserErrors.UserNotFound);

            var exam = await _db.Exams.FindAsync(examId, cancellationToken);

            if (exam == null)
                return Result.Failure<StudentExamDetails>(ExamErrors.ExamNotFound);

            var response = new StudentExamDetails();


            response.ExamId = examId;
            response.TotalGrade = exam.TotalGrade;
                
            response._questions = await _db.StudentAnswers
                .Where(x => x.ExamId == examId && x.StudentId == StudentId && !x.IsDeleted)
                .Select(x => new QuestionResponseV2
                {
                    QuestionId = x.QuestionId,
                    Content = x.Question.Content,
                    Grade = x.Question.Grade,
                    QuestionType = x.Question.QuestionType,
                    model_answer = x.Question.ModelAnswerId,
                    student_answer = x.StudentAnswer1,
                    _choices = _db.QuestionChoices
                            .Where(q => q.QuestionId == x.QuestionId)
                            .Select(qc => new ChoiceResponse
                            {
                                ChoiceId = qc.ChoiceId,
                                ChoiceContent = qc.Choice.Content
                            })
                            .ToList()
                

                }
                ).ToListAsync(cancellationToken);

            foreach( var item in response._questions) { response.StudentGrade += item.Grade; }

            return Result.Success<StudentExamDetails>(response);
        }

        public async Task<Result<ExamResponse>> getExamByIdV2(int examId , CancellationToken cancellationToken = default)
        {
            var exam = await _db.Exams.FirstOrDefaultAsync(x => x.Id == examId);

            if (exam == null)
                return Result.Failure<ExamResponse>(ExamErrors.ExamNotFound);

            var response = new ExamResponse
            {
                ExamId = exam.Id,
                TotalGrade = exam.TotalGrade,
                _questions = await _db.ExamQuestions
                   .Where(x => x.ExamId == exam.Id)
                   .Select(x => new QuestionResponseV1
                   {
                       QuestionId = x.QuestionId,
                       Content = x.Question.Content,
                       Grade = x.Question.Grade,
                       QuestionType = x.Question.QuestionType,
                       _choices = _db.QuestionChoices
                           .Where(q => q.QuestionId == x.QuestionId)
                           .Select(qc => new ChoiceResponse
                           {
                               ChoiceId = qc.ChoiceId,
                               ChoiceContent = qc.Choice.Content
                           })
                           .ToList()
                   })
                   .ToListAsync(cancellationToken)
            };

            return Result.Success(response);
        }
    }
}
