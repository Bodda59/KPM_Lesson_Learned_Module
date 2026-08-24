using System;
using System.Collections.Generic;
using System.Text;

namespace Domains.Entities
{
    public class ApplicationUser
    {
            public Guid Id { get; set; }
            public string Username { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string PasswordHash { get; set; } = string.Empty;
            public string Role { get; set; } = "User"; // e.g. "Admin", "User"
        
    }
}
