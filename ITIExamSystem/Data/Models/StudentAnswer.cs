using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class StudentAnswer
{
    public int StudentId { get; set; }

    public int ExamId { get; set; }

    public int QuestionId { get; set; }

    public int StudentAnswer1 { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Exam Exam { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
