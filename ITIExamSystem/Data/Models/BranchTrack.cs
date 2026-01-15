using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class BranchTrack
{
    public int BranchId { get; set; }

    public int TrackId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual ICollection<InstructorCourse> InstructorCourses { get; set; } = new List<InstructorCourse>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual Track Track { get; set; } = null!;
}
