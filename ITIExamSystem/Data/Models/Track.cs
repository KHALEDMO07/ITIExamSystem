using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class Track
{
    public int Id { get; set; }

    public string TrackName { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public virtual ICollection<BranchTrackInstructor> BranchTrackInstructors { get; set; } = new List<BranchTrackInstructor>();

    public virtual ICollection<BranchTrack> BranchTracks { get; set; } = new List<BranchTrack>();

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
