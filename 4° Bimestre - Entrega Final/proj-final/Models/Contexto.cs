using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proj_final.Classes
{
    public class Contexto : DbContext
    {
        public DbSet<Venda> Venda { get; set; }
        public DbSet<Fornecedor> Fornecedor { get; set; }
        public DbSet<Funcionario> Funcionario { get; set; }
        public DbSet<Compras> Compras { get; set; }
        public DbSet<Jogo> Jogo { get; set; }
        public DbSet<ComprasJogo> ComprasJogo { get; set; }
        public DbSet<VendaJogo> VendaJogo { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
            optionsBuilder.UseNpgsql("");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ComprasJogo>()
                .HasKey(c => new { c.IdCompra, c.IdProduto, c.IdFornecedor });

            modelBuilder.Entity<VendaJogo>()
                .HasKey(c => new { c.IdVenda, c.IdProduto, c.IdFuncionario });
        }
    }
}