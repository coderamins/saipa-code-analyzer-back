using Microsoft.EntityFrameworkCore;
using SaipaCodeAnalyzer.Domain.Entities;
using SaipaCodeAnalyzer.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaipaCodeAnalyzer.Infrastructure
{
    public class ApplicationDBcontext:DbContext
    {
        public ApplicationDBcontext(DbContextOptions<ApplicationDBcontext> options):base(options)
        {            
        }

        public DbSet<Project> Projects { get; set; }
    }
}
