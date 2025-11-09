using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Authentication_Authorization.Models;

namespace Authentication_Authorization.Students
{
    public class Authentication_AuthorizationContext : DbContext
    {
        public Authentication_AuthorizationContext (DbContextOptions<Authentication_AuthorizationContext> options)
            : base(options)
        {
        }

        public DbSet<Authentication_Authorization.Models.Student> Student { get; set; } = default!;
    }
}
