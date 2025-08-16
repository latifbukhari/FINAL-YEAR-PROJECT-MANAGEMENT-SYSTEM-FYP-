using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Jury
    {
        public int JuryId { get; set; }
        public string JuryName { get; set; }

        public virtual ICollection<Judge> Judges { get; set; }
        public virtual ICollection<Group> Groups { get; set; }

        public virtual ICollection<Proposal> Proposals { get; set; }
        public Jury()
        {
            Judges = new HashSet<Judge>();
            Groups = new HashSet<Group>();
            Proposals = new HashSet<Proposal>();
        }
    }

}