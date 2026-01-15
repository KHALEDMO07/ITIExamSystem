namespace ITIExamSystem.Contracts
{
    public class ExamResponseV2
    {
        public int ExamId { get; set; }

        public int CourseId { get; set; }

        public required string CourseName { get; set; }

        public decimal TotalGrade { get; set; }

    }
}
