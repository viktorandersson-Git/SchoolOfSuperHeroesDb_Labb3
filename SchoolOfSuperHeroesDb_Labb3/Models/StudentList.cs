using System;
using System.Collections.Generic;

namespace SchoolOfSuperHeroesDb_Labb3.Models;

public partial class StudentList
{
    public int Id { get; set; }

    public int? StudentId { get; set; }

    public int? SubjectId { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual Student? Student { get; set; }

    public virtual Subject? Subject { get; set; }
}
