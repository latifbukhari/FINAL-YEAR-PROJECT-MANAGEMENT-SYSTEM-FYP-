using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Task
    {
        public int TaskID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public int GroupId { get; set; }
        public string FilePath { get; set; } // Task File Path
        public string SubmittedFilePath { get; set; } // Submitted File Path
        //public int? Marks { get; set; } // Marks assigned by the supervisor
        public DateTime? SubmissionDate { get; set; }
        public string Remark { get; set; }
        public virtual Group Group { get; set; }
    }
}