using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RiftboundTracker.Models;

namespace RiftboundTracker.Data;

public partial class RiftboundTrackerContext : DbContext
{
    public RiftboundTrackerContext()
    {
    }

    public RiftboundTrackerContext(DbContextOptions<RiftboundTrackerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Card> Cards { get; set; }

    public virtual DbSet<CollectionEntry> CollectionEntries { get; set; }

    public virtual DbSet<Set> Sets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var config = new ConfigurationBuilder()
                .AddUserSecrets<RiftboundTrackerContext>()
                .Build();

            string connectionString = config.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Card>(entity =>
        {
            entity.HasKey(e => e.CardId).HasName("PK__Cards__55FECDAE0AF50D07");

            entity.HasOne(d => d.Set).WithMany(p => p.Cards)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cards__SetId__4D94879B");
        });

        modelBuilder.Entity<CollectionEntry>(entity =>
        {
            entity.HasKey(e => e.CardId).HasName("PK__Collecti__55FECDAE9A804164");

            entity.Property(e => e.CardId).ValueGeneratedNever();

            entity.HasOne(d => d.Card).WithOne(p => p.CollectionEntry)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Collectio__CardI__6FE99F9F");
        });

        modelBuilder.Entity<Set>(entity =>
        {
            entity.HasKey(e => e.SetId).HasName("PK__Sets__7E08471D1479C431");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
