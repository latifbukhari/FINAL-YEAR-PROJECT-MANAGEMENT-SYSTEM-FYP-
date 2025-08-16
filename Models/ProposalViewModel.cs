using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
	public class ProposalViewModel
	{
        public int ProposalId { get; set; }
        public string ProposalTitle { get; set; }
        public string ProposalDescription { get; set; }
        public int JuryId { get; set; }  // Assuming Jury has a name
        public int GroupId { get; set; }
    }
}