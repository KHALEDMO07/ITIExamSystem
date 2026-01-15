using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class BranchTrackInstructor
{
    public int BranchId { get; set; }

    public int TrackId { get; set; }

    public int InstructorId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Instructor Instructor { get; set; } = null!;

    public virtual Track Track { get; set; } = null!;
}
