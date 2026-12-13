using System;
using System.Collections.Generic;

namespace Labb3SchoolApp.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }

    public string? PersonalNumber { get; set; }

    public int? ClassId { get; set; }

    public virtual Class? Class { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
