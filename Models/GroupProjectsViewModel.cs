using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class GroupProjectsViewModel
    {
        public string ProjectTitle { get; set; }
        public string Description { get; set; }
        public DateTime? SubmissionDate { get; set; } // Nullable to handle empty dates
        public string SubmissionFilePath { get; set; }
        public string GroupName { get; set; }
        //public IEnumerable<Project> Projects { get; set; }
        //public IEnumerable<Group> Groups { get; set; }
    }
}