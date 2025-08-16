using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; } // Primary Key
        public int GroupId { get; set; }
        public int SupervisorId { get; set; }
        public DateTime Date { get; set; }
        public bool Status { get; set; }

        // Navigation properties
        public virtual Group Group { get; set; }
       
        public virtual Supervisor Supervisor { get; set; }
    }
    

}