using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using On_thi_cuoi_ki.Models;

namespace On_thi_cuoi_ki.Data
{
    public class On_thi_cuoi_kiContext : DbContext
    {
        public On_thi_cuoi_kiContext (DbContextOptions<On_thi_cuoi_kiContext> options)
            : base(options)
        {
        }

        public DbSet<On_thi_cuoi_ki.Models.Genre> Genre { get; set; } = default!;
        public DbSet<On_thi_cuoi_ki.Models.Band> Band { get; set; } = default!;
    }
}
