using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Admin
    {   
            public int AdminId { get; set; } // Primary Key
            public string Username { get; set; }
            public string Password { get; set; }
             public string Role { get; set; }
    }
}