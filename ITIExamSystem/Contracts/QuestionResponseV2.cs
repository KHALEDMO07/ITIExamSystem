namespace ITIExamSystem.Contracts
{
    public class QuestionResponseV2
    {
        public int QuestionId { get; set; }

        public required string Content { get; set; }

        public decimal Grade { get; set; }

        public int model_answer {  get; set; }

        public int student_answer { get; set; }
        public string? QuestionType { get; set; }


        public List<ChoiceResponse> _choices { get; set; } = [];
    }
}
