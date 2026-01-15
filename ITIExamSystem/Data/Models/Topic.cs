using System;
using System.Collections.Generic;

namespace ITIExamSystem.Data.Models;

public partial class Topic
{
    public int Id { get; set; }

    public string TopicName { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<CourseTopic> CourseTopics { get; set; } = new List<CourseTopic>();
}
