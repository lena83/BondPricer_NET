using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BondsData
{
    public class BondsDbContext : DbContext
    {
        public BondsDbContext(DbContextOptions<BondsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bond> Bonds { get; set; } = default!;
    }
}
