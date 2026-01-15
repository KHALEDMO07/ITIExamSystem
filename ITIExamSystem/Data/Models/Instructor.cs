using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class Instructor
{
    public int Id { get; set; }

    public decimal Salary { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<BranchTrackInstructor> BranchTrackInstructors { get; set; } = new List<BranchTrackInstructor>();

    public virtual User IdNavigation { get; set; } = null!;

    public virtual ICollection<InstructorCourse> InstructorCourses { get; set; } = new List<InstructorCourse>();
}
