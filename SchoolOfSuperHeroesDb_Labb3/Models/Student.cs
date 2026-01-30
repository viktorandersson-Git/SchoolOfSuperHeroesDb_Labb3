using System;
using System.Collections.Generic;

namespace SchoolOfSuperHeroesDb_Labb3.Models;

public partial class Student
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Scnumber { get; set; }

    public int? ClassId { get; set; }

    public virtual Class? Class { get; set; }

    public virtual ICollection<StudentList> StudentLists { get; set; } = new List<StudentList>();
}
