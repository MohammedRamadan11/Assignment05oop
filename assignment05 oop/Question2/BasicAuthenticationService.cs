using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment05_oop.Question2
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private string storedUsername = "Mohammed";
        private string storedPassword = "1234";
        private string storedRole = "Administrator";

        public bool AuthenticateUser(string username, string password)
        {
            return username == storedUsername && password == storedPassword;
        }
        public bool AuthorizeUser(string username, string role)
        {
            return username == storedUsername && role == storedRole;
        }
    }
}
