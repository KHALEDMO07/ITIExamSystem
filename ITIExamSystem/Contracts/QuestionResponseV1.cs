namespace ITIExamSystem.Contracts
{
    public class QuestionResponseV1
    {
        public int QuestionId { get; set; }

        public required string Content { get; set; }

        public decimal Grade { get; set; }

        public string? QuestionType { get; set; }


        public List<ChoiceResponse> _choices { get; set; } = [];

    }
}
