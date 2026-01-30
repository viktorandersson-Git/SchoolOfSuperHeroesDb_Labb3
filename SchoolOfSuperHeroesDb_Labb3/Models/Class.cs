using System;
using System.Collections.Generic;

namespace SchoolOfSuperHeroesDb_Labb3.Models;

public partial class Class
{
    public int Id { get; set; }

    public int? Mentor { get; set; }

    public string? ClassName { get; set; }

    public virtual Staff? MentorNavigation { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
