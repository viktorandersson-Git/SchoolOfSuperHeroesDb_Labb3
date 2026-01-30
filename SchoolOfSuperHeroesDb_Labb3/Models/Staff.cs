using System;
using System.Collections.Generic;

namespace SchoolOfSuperHeroesDb_Labb3.Models;

public partial class Staff
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public int? RoleId { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
