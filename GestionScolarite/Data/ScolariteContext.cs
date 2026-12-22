using System;
using System.Collections.Generic;
using GestionScolarite.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionScolarite.Data;

public partial class ScolariteContext : DbContext
{
    public ScolariteContext(DbContextOptions<ScolariteContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Etudiant> Etudiants { get; set; }

    public virtual DbSet<Filiere> Filieres { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Etudiant>(entity =>
        {
            entity.HasKey(e => e.EtudiantId).HasName("PK__Etudiant__E0BCA25456BBE28C");

            entity.HasOne(d => d.Filiere).WithMany(p => p.Etudiants)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Etudiant_Filiere");
        });

        modelBuilder.Entity<Filiere>(entity =>
        {
            entity.HasKey(e => e.FiliereId).HasName("PK__Filiere__06F9FDB4708BFE1E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
