using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class Student
{
    public int Id { get; set; }

    public string Faculty { get; set; } = null!;

    public int GraduationYear { get; set; }

    public string Grade { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public int? BranchId { get; set; }

    public int? TrackId { get; set; }

    public virtual BranchTrack? BranchTrack { get; set; }

    public virtual User IdNavigation { get; set; } = null!;

    public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual ICollection<StudentExam> StudentExams { get; set; } = new List<StudentExam>();
}
