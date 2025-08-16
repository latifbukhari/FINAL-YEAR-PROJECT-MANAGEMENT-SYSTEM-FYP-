using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace WebApplication13.Models
{
    public class Group
    {
        public int GroupId { get; set; } // Primary Key
        [Required]
        [RegularExpression("^(?=.*[A-Za-z])(?=.*\\d)[A-Za-z\\d]+$", ErrorMessage = "Group name must contain both letters and numbers.")]
        [Remote("IsGroupNameAvailable", "Group", ErrorMessage = "Group name already exists.")]
        public string GroupName { get; set; }
        //public string Email { get; set; }  // ✅ New Email Field
        public string Password { get;set; }
        public int? SupervisorId { get; set; } // Nullable Foreign Key

        public int? JuryId { get; set; } // Nullable Foreign Key for Jury
        public bool IsTerminated { get; set; }

        // Navigation property for the Supervisor this group belongs to
        public virtual Supervisor Supervisor { get; set; }

        // Navigation property for students in this group
        public virtual ICollection<Student> Students { get; set; }
        public virtual ICollection<Task> Tasks { get; set; }
        public virtual Jury Jury { get; set; }
        public virtual ICollection<Project> Projects { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }

        public virtual ICollection<Proposal> Proposals { get; set; }
        public Group()
        {
            Students = new HashSet<Student>();
            Proposals = new HashSet<Proposal>();
        }
    }
}
