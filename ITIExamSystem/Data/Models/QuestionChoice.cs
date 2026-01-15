using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class QuestionChoice
{
    public int QuestionId { get; set; }

    public int ChoiceId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Choice Choice { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
