namespace ITIExamSystem.Contracts
{
    public class CourseResponse
    {
        public int Id { get; set; }

        public string CourseName { get; set; } = null!;

        public string? Description { get; set; }
    }
}
