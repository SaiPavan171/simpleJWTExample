using System;
using System.Collections.Generic;
using System.Text;

namespace simpleJWTExample.Models.DTOs
{
    public class Register
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }
    }
}
