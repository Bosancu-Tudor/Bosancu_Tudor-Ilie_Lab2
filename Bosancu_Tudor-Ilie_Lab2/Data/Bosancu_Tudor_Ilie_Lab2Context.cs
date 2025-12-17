using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Bosancu_Tudor_Ilie_Lab2.Models;

namespace Bosancu_Tudor_Ilie_Lab2.Data
{
    public class Bosancu_Tudor_Ilie_Lab2Context : DbContext
    {
        public Bosancu_Tudor_Ilie_Lab2Context (DbContextOptions<Bosancu_Tudor_Ilie_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Bosancu_Tudor_Ilie_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Bosancu_Tudor_Ilie_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Bosancu_Tudor_Ilie_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Bosancu_Tudor_Ilie_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Bosancu_Tudor_Ilie_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;

    }
}
