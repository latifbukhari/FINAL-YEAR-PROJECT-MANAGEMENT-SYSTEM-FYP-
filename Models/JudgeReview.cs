using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class JudgeReview
    {
        public int JudgeReviewId { get; set; }
        public int ProposalId { get; set; }
        public int JudgeId { get; set; }
        public string Decision { get; set; } // "Approved" or "Rejected"

        public virtual Proposal Proposal { get; set; }
        public virtual Judge Judge { get; set; }
    }
}