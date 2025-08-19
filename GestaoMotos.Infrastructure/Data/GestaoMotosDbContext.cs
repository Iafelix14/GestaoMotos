using Microsoft.EntityFrameworkCore;
using GestaoMotos.Domain.Entities;
using GestaoMotos.Domain.Enums;

namespace GestaoMotos.Infrastructure.Data
{
    public class GestaoMotosDbContext : DbContext
    {
        public GestaoMotosDbContext(DbContextOptions<GestaoMotosDbContext> options) : base(options)
        {
        }

        public DbSet<Moto> Motos { get; set; }
        public DbSet<Entregador> Entregadores { get; set; }
        public DbSet<Locacao> Locacoes { get; set; }
        public DbSet<Notificacao> Notificacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da entidade Moto
            modelBuilder.Entity<Moto>(entity =>
            {
                entity.HasKey(e => e.Identificador);
                entity.Property(e => e.Identificador).HasMaxLength(50);
                entity.Property(e => e.Modelo).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Placa).HasMaxLength(10).IsRequired();
                entity.HasIndex(e => e.Placa).IsUnique();
                entity.Property(e => e.Ano).IsRequired();
                entity.Property(e => e.DataCriacao).IsRequired();
            });

            // Configuração da entidade Entregador
            modelBuilder.Entity<Entregador>(entity =>
            {
                entity.HasKey(e => e.Identificador);
                entity.Property(e => e.Identificador).HasMaxLength(50);
                entity.Property(e => e.Nome).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Cnpj).HasMaxLength(14).IsRequired();
                entity.HasIndex(e => e.Cnpj).IsUnique();
                entity.Property(e => e.NumeroCnh).HasMaxLength(20).IsRequired();
                entity.HasIndex(e => e.NumeroCnh).IsUnique();
                entity.Property(e => e.TipoCnh).HasConversion<int>().IsRequired();
                entity.Property(e => e.DataNascimento).IsRequired();
                entity.Property(e => e.ImagemCnhPath).HasMaxLength(500);
                entity.Property(e => e.DataCriacao).IsRequired();
            });

            // Configuração da entidade Locacao
            modelBuilder.Entity<Locacao>(entity =>
            {
                entity.HasKey(e => e.Identificador);
                entity.Property(e => e.Identificador).HasMaxLength(50);
                entity.Property(e => e.EntregadorId).HasMaxLength(50).IsRequired();
                entity.Property(e => e.MotoId).HasMaxLength(50).IsRequired();
                entity.Property(e => e.DataInicio).IsRequired();
                entity.Property(e => e.DataTermino).IsRequired();
                entity.Property(e => e.DataPrevisaoTermino).IsRequired();
                entity.Property(e => e.Plano).IsRequired();
                entity.Property(e => e.ValorDiaria).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(e => e.ValorTotal).HasColumnType("decimal(10,2)");
                entity.Property(e => e.DataCriacao).IsRequired();

                // Relacionamentos
                entity.HasOne(e => e.Entregador)
                      .WithMany(e => e.Locacoes)
                      .HasForeignKey(e => e.EntregadorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Moto)
                      .WithMany(e => e.Locacoes)
                      .HasForeignKey(e => e.MotoId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuração da entidade Notificacao
            modelBuilder.Entity<Notificacao>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MotoId).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Mensagem).HasMaxLength(500).IsRequired();
                entity.Property(e => e.DataCriacao).IsRequired();
                entity.Property(e => e.Processada).IsRequired();
            });
        }
    }
}

