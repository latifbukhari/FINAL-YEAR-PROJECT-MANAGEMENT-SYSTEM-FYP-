using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Supervisor
    {
        public int SupervisorId { get; set; } // Primary Key
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }

        public string WhatsAppNumber { get; set; }

        //public virtual ICollection<SupervisorGroups> SupervisorGroups { get; set; }


        //Navigation property to the groups this supervisor is assigned to
        public virtual ICollection<Group> Groups { get; set; }

        public Supervisor()
        {
            Groups = new HashSet<Group>();
        }
    }

}