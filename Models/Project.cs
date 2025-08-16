using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Project
    {
        public int ProjectID { get; set; }
        public int GroupId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string SubmissionFilePath { get; set; }
        public DateTime? SubmissionDate { get; set; }

        public virtual Group Group { get; set; }
    }
}