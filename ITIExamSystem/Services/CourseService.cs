using AutoMapper;
using ITIExamSystem.Contracts;
using ITIExamSystem.Data.ApplicationDbContext;
using ITIExamSystem.Errors;

namespace ITIExamSystem.Services
{
    public class CourseService(ApplicationDbContext db , IMapper mapper) : ICourseService
    {
        private readonly ApplicationDbContext _db = db;
        private readonly IMapper _mapper = mapper;

        public async Task<Result<IEnumerable<CourseResponse>>> getInstructorTrackCoursesPerBranchAsync(int instructorId , int branchId
            , int trackId , CancellationToken cancellationToken = default)
        {
            var instructorExist = await _db.Instructors.AnyAsync(x => x.Id == instructorId);

            if (!instructorExist)
                return Result.Failure<IEnumerable<CourseResponse>>(UserErrors.UserNotFound);

            var branchExist = await _db.Branches.AnyAsync(x => x.Id == branchId);

            if (!branchExist)
                return Result.Failure<IEnumerable<CourseResponse>>(BranchErrors.BranchNotFound);

            var trackExist = await _db.Tracks.AnyAsync(x => x.Id == trackId);

             if(!trackExist)
                return Result.Failure<IEnumerable<CourseResponse>>(TrackErrors.TrackNotFound);

             var response = await _db.InstructorCourses
                .Where(x => x.InstructorId == instructorId && x.BranchId == branchId && x.TrackId == trackId && !x.IsDeleted)
                .Select(x => new CourseResponse
                {
                    Id = x.CourseId, 
                    CourseName = x.Course.CourseName, 
                    Description = x.Course.Description
                })
                .ToListAsync(cancellationToken);

            return Result.Success<IEnumerable<CourseResponse>>(response);

        }
        public async Task<Result<IEnumerable<CourseResponse>>> getInstructorCoursesAsync(int instructorId, CancellationToken cancellationToken = default)
        {
            var instructorExist = await _db.Instructors.AnyAsync(x => x.Id == instructorId);

            if (!instructorExist)
                return Result.Failure<IEnumerable<CourseResponse>>(UserErrors.UserNotFound);

            var response = await _db.InstructorCourses
                .Where(x => x.InstructorId == instructorId && !x.IsDeleted)
                .Select(x => new CourseResponse
                {
                    Id = x.CourseId,
                    CourseName = x.Course.CourseName,
                    Description = x.Course.Description
                })
                .Distinct()
                .ToListAsync(cancellationToken);

            return Result.Success<IEnumerable<CourseResponse>>(response);
        }

        public async Task<Result<IEnumerable<CourseResponse>>>getStudentCoursesAsync(int studentId , CancellationToken cancellationToken = default)
        {
            var isStudentExist = await _db.Students.AnyAsync(y => y.Id == studentId && !y.IsDeleted,cancellationToken);

            if (!isStudentExist)
                return Result.Failure<IEnumerable<CourseResponse>>(UserErrors.UserNotFound); 

            var response = await _db.StudentCourses
                .Where(x => x.StudentId == studentId && !x.IsDeleted)
                .Select(x => new CourseResponse
                {
                    Id = x.CourseId, 
                    CourseName = x.Course.CourseName,
                    Description= x.Course.Description
                })
                .ToListAsync(cancellationToken);

            return Result.Success<IEnumerable<CourseResponse>>(response);

        }

        public async Task<Result<CourseResponse>>getCourseByIdAsync(int courseId , CancellationToken cancellationToken = default)
        {
            var course = await _db.Courses.FindAsync(courseId, cancellationToken);


            if(course == null) 
                return Result.Failure<CourseResponse>(CourseErrors.CourseNotFound);

            var response = _mapper.Map<CourseResponse>(course);

            return Result.Success<CourseResponse>(response);
        }
    }
}
