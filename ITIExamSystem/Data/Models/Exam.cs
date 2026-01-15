using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class Exam
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    public decimal TotalGrade { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();

    public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();

    public virtual ICollection<StudentExam> StudentExams { get; set; } = new List<StudentExam>();
}
