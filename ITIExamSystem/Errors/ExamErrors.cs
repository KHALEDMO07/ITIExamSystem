namespace ITIExamSystem.Errors
{
    public static class ExamErrors
    {
        public static readonly Error ExamAddingError =
          new("Exam.Exam has not added", "Exam Has Not Added", StatusCodes.Status500InternalServerError);


        public static readonly Error StudentExamConflict =
        new("Exam.Conflict", "Student cannot take one exam twice", StatusCodes.Status409Conflict);

        public static readonly Error ExamAnswerSavingError =
          new("Exam.ExamAnswerSavingError", "ExamAnswerSavingError", StatusCodes.Status500InternalServerError);


        public static readonly Error ExamNotFound =
           new("Exam.Exam Is Not Found", "Exam Is Not Found", StatusCodes.Status404NotFound);
    }
}
