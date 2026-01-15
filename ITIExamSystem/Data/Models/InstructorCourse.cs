using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class InstructorCourse
{
    public int InstructorId { get; set; }

    public int CourseId { get; set; }

    public bool IsDeleted { get; set; }

    public int BranchId { get; set; }

    public int TrackId { get; set; }

    public virtual BranchTrack BranchTrack { get; set; } = null!;

    public virtual Course Course { get; set; } = null!;

    public virtual Instructor Instructor { get; set; } = null!;
}
