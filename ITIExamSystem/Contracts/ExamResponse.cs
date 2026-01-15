namespace ITIExamSystem.Contracts
{
    public class ExamResponse
    {
        public int ExamId { get; set; }

        public decimal TotalGrade { get; set; }

        public List<QuestionResponseV1> _questions { get; set; } = []; 
    }
}
