using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DzValidationAtribute.Models;

namespace DzValidationAtribute.Data
{
    public class DzValidationAtributeContext : DbContext
    {
        public DzValidationAtributeContext (DbContextOptions<DzValidationAtributeContext> options)
            : base(options)
        {
        }

        public DbSet<DzValidationAtribute.Models.RegisterViewModel> RegisterViewModel { get; set; } = default!;
    }
}
