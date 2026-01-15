namespace ITIExamSystem.Contracts
{
    public class GenerateExam
    {
        public required string CourseName { get; set; }

        public int numOfTF { get; set; }

        public int numOfMCQ { get; set; }
    }
}
