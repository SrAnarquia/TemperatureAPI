using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TemperatureApi.Models;

public partial class ApiRobotContext : DbContext
{
    public ApiRobotContext()
    {
    }

    public ApiRobotContext(DbContextOptions<ApiRobotContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Temperature> Temperatures { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Temperature>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Temperat__3214EC07DDFDAA71");

            entity.ToTable("Temperature", "Variables");

            entity.Property(e => e.CreationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdSesion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Value).HasColumnType("decimal(10, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
