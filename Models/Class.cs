using System;
using System.Collections.Generic;

namespace Labb3SchoolApp.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public int? ClassResponsId { get; set; }

    public virtual Employee? ClassRespons { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
