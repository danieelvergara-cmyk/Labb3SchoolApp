using System;
using System.Collections.Generic;

namespace Labb3SchoolApp.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int? StudentId { get; set; }

    public string? Grade1 { get; set; }

    public string? Review { get; set; }

    public DateOnly? GradeDate { get; set; }

    public int? GradeSetterId { get; set; }

    public int? InCourseId { get; set; }

    public virtual Employee? GradeSetter { get; set; }

    public virtual Course? InCourse { get; set; }

    public virtual Student? Student { get; set; }
}
