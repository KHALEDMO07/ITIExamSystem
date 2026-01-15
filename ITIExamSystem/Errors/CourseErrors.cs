namespace ITIExamSystem.Errors
{
    public static class CourseErrors
    {
        public static readonly Error CourseNotFound =
           new("Course.Course Is Not Found", "Course Is Not Found", StatusCodes.Status404NotFound);

        public static readonly Error studentTookExamInThisCourseBeofore =
          new("Course.Exam Conflict", "Student Took Exam In This Course Beofore.", StatusCodes.Status409Conflict);
    }
}
