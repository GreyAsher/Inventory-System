using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; } // This will be the primary key by convention

        public string Username { get; set; }
        public string Password { get; set; }
    }
}
