using Microsoft.EntityFrameworkCore;
using CorretoraImobiliaria.Domain.Entities;

namespace CorretoraImobiliaria.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { }

        public DbSet<Imovel> Imoveis { get; set; }
        public DbSet<Proprietario> Proprietarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Configuração de herança (TPH)
            modelBuilder.Entity<Imovel>()
                .HasDiscriminator<string>("Tipo")
                .HasValue<Casa>("Casa")
                .HasValue<Apartamento>("Apartamento");

            // 🔹 Configuração de Imovel
            modelBuilder.Entity<Imovel>()
                .HasKey(i => i.Id);

            modelBuilder.Entity<Imovel>()
                .Property(i => i.Id)
                .ValueGeneratedOnAdd(); // 👈 Gera AUTO_INCREMENT

            modelBuilder.Entity<Imovel>()
                .HasOne(i => i.Proprietario)
                .WithMany()
                .HasForeignKey("ProprietarioId")
                .IsRequired();

            // 🔹 Configuração de Proprietario
            modelBuilder.Entity<Proprietario>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Proprietario>()
                .Property(p => p.Id)
                .ValueGeneratedOnAdd(); // 👈 Gera AUTO_INCREMENT

            modelBuilder.Entity<Proprietario>()
                .HasIndex(p => p.CPF)
                .IsUnique();

            modelBuilder.Entity<Proprietario>()
                .Property(p => p.CPF)
                .HasMaxLength(11)
                .IsRequired();
        }
    }
}