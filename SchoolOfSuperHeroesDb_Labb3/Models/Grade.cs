using System;
using System.Collections.Generic;

namespace SchoolOfSuperHeroesDb_Labb3.Models;

public partial class Grade
{
    public int Id { get; set; }

    public int? StaffId { get; set; }

    public string? Score { get; set; }

    public DateOnly? ScoreDate { get; set; }

    public int? StudentListId { get; set; }

    public virtual Staff? Staff { get; set; }

    public virtual StudentList? StudentList { get; set; }
}
