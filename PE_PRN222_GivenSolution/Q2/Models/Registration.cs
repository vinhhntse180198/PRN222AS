using System;
using System.Collections.Generic;

namespace Q2.Models;

public partial class Registration
{
    public int RegId { get; set; }

    public int StudentId { get; set; }

    public string CourseCode { get; set; } = null!;

    public string CourseName { get; set; } = null!;

    public int Credits { get; set; }

    public string Semester { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
