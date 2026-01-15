using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class Choice
{
    public int Id { get; set; }

    public string Content { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public virtual ICollection<QuestionChoice> QuestionChoices { get; set; } = new List<QuestionChoice>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
}
