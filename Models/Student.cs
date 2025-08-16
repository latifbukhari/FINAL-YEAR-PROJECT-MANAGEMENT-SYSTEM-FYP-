using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Student
    {
        public int StudentId { get; set; } // Primary Key
        public string Name { get; set; }
        public int GroupId { get; set; }

        // Navigation property to group
        public virtual Group Group { get; set; }

    }
}