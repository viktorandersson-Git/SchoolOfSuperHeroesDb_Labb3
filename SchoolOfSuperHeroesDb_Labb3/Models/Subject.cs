using System;
using System.Collections.Generic;

namespace SchoolOfSuperHeroesDb_Labb3.Models;

public partial class Subject
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? StaffId { get; set; }

    public virtual Staff? Staff { get; set; }

    public virtual ICollection<StudentList> StudentLists { get; set; } = new List<StudentList>();
}
