namespace ITIExamSystem.Contracts
{
    public class StudentExamDetails
    {
        public int ExamId { get; set; }

        public decimal StudentGrade { get; set; }
        public decimal TotalGrade { get; set; }

        public List<QuestionResponseV2> _questions { get; set; } = [];
    }
}
