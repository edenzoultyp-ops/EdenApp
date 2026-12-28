using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdenApp.Models
{
    public class AppUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPassword { get; set; }
        public string? UserMobile { get; set; }
        public bool IsAdmin { get; set; } = false;

        public AppUser(string? firstName, string? lastName, string? userEmail, string? userPassword, string? userMobile)
        {
            FirstName = firstName;
            LastName = lastName;
            UserEmail = userEmail;
            UserPassword = userPassword;
            UserMobile = userMobile;
        }

        public AppUser()
        {
            FirstName = null;
            LastName = null;
            UserEmail = null;
            UserPassword = null;
            UserMobile = null;
            IsAdmin = false;
        }
    }
}
