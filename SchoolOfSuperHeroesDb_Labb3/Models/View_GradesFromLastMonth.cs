using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolOfSuperHeroesDb_Labb3.Models
{
    public class View_GradesFromLastMonth
    {
        public string StudentNames { get; set; }
        public string Subject { get; set; }
        public string Score { get; set; }
        public DateTime ScoreDate { get; set; }
        public string TeacherName { get; set; }
    }
}
