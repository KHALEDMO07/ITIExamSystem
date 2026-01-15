using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class Question
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    public int ModelAnswerId { get; set; }

    public string Content { get; set; } = null!;

    public decimal Grade { get; set; }

    public bool IsDeleted { get; set; }

    public string? QuestionType { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();

    public virtual Choice ModelAnswer { get; set; } = null!;

    public virtual ICollection<QuestionChoice> QuestionChoices { get; set; } = new List<QuestionChoice>();

    public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
}
