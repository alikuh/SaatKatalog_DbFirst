using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SaatKatalog_DbFirst.Models;

public partial class SaatKatalogDbContext : DbContext
{
    public SaatKatalogDbContext()
    {
    }

    public SaatKatalogDbContext(DbContextOptions<SaatKatalogDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Markalar> Markalars { get; set; }

    public virtual DbSet<Modeller> Modellers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=Desktop-TPF4S3N\\SQLEXPRESS;Initial Catalog=SaatKatalogDB;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Markalar>(entity =>
        {
            entity.HasKey(e => e.MarkaId);

            entity.ToTable("Markalar");
        });

        modelBuilder.Entity<Modeller>(entity =>
        {
            entity.HasKey(e => e.ModelId);

            entity.ToTable("Modeller");

            entity.HasIndex(e => e.MarkaFkId, "IX_Modeller_MarkaFkId");

            entity.Property(e => e.Fiyat).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MarkaFk).WithMany(p => p.Modellers).HasForeignKey(d => d.MarkaFkId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
