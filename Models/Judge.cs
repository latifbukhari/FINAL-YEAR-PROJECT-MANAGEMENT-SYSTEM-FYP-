using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Judge
    {
        public int JudgeId { get; set; }
        public string Name { get; set; }
        public string password {  get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int? JuryId { get; set; } // Assigned Jury (nullable)

        public virtual Jury Jury { get; set; }
        public virtual ICollection<JudgeReview> JudgeReviews { get; set; }
    }

}