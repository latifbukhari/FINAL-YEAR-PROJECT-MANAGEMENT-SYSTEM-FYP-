using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Proposal
    {
        public int ProposalId { get; set; }
        public int GroupId { get; set; } // Foreign key
        public int JuryId { get; set; } // Foreign key
        public string ProposalTitle { get; set; }
        public string ProposalDescription { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected
        public int ApprovalsCount { get; set; } // Number of judges that approved the proposal
        public int RejectionsCount { get; set; }
        public string FilePath { get; set; }

        // Navigation properties
        public virtual Group Group { get; set; }
        public virtual Jury Jury { get; set; }
        public virtual ICollection<JudgeReview> JudgeReviews { get; set; }

        public Proposal()
        {
            JudgeReviews = new HashSet<JudgeReview>();
        }
    }

}