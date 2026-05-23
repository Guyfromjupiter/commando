using System.Data.Common;
using commando.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace commando.Data
{
    public class CommandoContext : DbContext
    {
        public CommandoContext(DbContextOptions<CommandoContext> opt ) : base(opt)
        {
            
        }
        public DbSet<Command> Commands { get; set; }
    }
}