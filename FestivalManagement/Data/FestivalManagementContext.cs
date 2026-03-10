using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FestivalManagement.Models;

namespace FestivalManagement.Data
{
    public class FestivalManagementContext : DbContext
    {
        public FestivalManagementContext (DbContextOptions<FestivalManagementContext> options)
            : base(options)
        {
        }

        public DbSet<FestivalManagement.Models.Organizer> Organizer { get; set; } = default!;
    }
}
