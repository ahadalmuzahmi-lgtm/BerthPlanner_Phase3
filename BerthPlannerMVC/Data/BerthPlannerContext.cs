using System;
using System.Collections.Generic;
using BerthPlannerMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BerthPlannerMVC.Data;

public partial class BerthPlannerContext : DbContext
{
    public BerthPlannerContext(DbContextOptions<BerthPlannerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Berth> Berths { get; set; }

    public virtual DbSet<BerthRequest> BerthRequests { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Vessel> Vessels { get; set; }

    public virtual DbSet<VwBerthRequestDetail> VwBerthRequestDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Berth>(entity =>
        {
            entity.HasKey(e => e.BerthId).HasName("PK__Berths__1E126119D59547FA");

            entity.Property(e => e.BerthName).HasMaxLength(100);
        });

        modelBuilder.Entity<BerthRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__BerthReq__33A8517A98F928FB");

            entity.Property(e => e.RequestDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.SupervisorNote).HasMaxLength(500);

            entity.HasOne(d => d.Berth).WithMany(p => p.BerthRequests)
                .HasForeignKey(d => d.BerthId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BerthRequ__Berth__6D0D32F4");

            entity.HasOne(d => d.Vessel).WithMany(p => p.BerthRequests)
                .HasForeignKey(d => d.VesselId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BerthRequ__Vesse__6C190EBB");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CF575A7AB");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E45A8D0047").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D1053403E2CF57").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Agent");
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<Vessel>(entity =>
        {
            entity.HasKey(e => e.VesselId).HasName("PK__Vessels__9148DE834F7C98E7");

            entity.HasIndex(e => e.Imonumber, "UQ__Vessels__97CAFC93B2329C18").IsUnique();

            entity.Property(e => e.AgentEmail).HasMaxLength(255);
            entity.Property(e => e.AgentName).HasMaxLength(100);
            entity.Property(e => e.CargoType).HasDefaultValue(6);
            entity.Property(e => e.Imonumber)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("IMONumber");
            entity.Property(e => e.VesselName).HasMaxLength(100);
        });

        modelBuilder.Entity<VwBerthRequestDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_BerthRequestDetails");

            entity.Property(e => e.AgentName).HasMaxLength(100);
            entity.Property(e => e.BerthName).HasMaxLength(100);
            entity.Property(e => e.DurationHours).HasColumnType("numeric(17, 6)");
            entity.Property(e => e.Imonumber)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("IMONumber");
            entity.Property(e => e.RequestStatus)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.SupervisorNote).HasMaxLength(500);
            entity.Property(e => e.VesselName).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
