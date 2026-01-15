using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class Branch
{
    public int Id { get; set; }

    public string BranchName { get; set; } = null!;

    public string Location { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public virtual ICollection<BranchTrackInstructor> BranchTrackInstructors { get; set; } = new List<BranchTrackInstructor>();

    public virtual ICollection<BranchTrack> BranchTracks { get; set; } = new List<BranchTrack>();
}
