using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class GroupViewModel
    {
        public string GroupName { get; set; }
        public string SupervisorName { get; set; }
        public string SupervisorWhatsAppNumber { get; set; }

        public string IsSubmissionDone { get; set; }
    }
}