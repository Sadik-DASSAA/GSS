using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GestionSalleSport_Web.Models;

public partial class GestionSalleSportCompletContext : DbContext
{
    public GestionSalleSportCompletContext()
    {
    }

    public GestionSalleSportCompletContext(DbContextOptions<GestionSalleSportCompletContext> options)
        : base(options)
    {
    }
    public virtual DbSet<Reservation> Reservations { get; set; } = null!;
    public virtual DbSet<Activite> Activites { get; set; }

    public virtual DbSet<Adherent> Adherents { get; set; }

    public virtual DbSet<Coach> Coachs { get; set; }

    public virtual DbSet<Contrat> Contrats { get; set; }

    public virtual DbSet<Paiement> Paiements { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Seance> Seances { get; set; }

    public virtual DbSet<TypesAbonnement> TypesAbonnements { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=SADIK;Database=GestionSalleSport_Complet;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activite>(entity =>
        {
            entity.HasKey(e => e.IdActivite).HasName("PK__Activite__EB66AD3F2FADFFF7");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.NomActivite).HasMaxLength(50);
        });

        modelBuilder.Entity<Adherent>(entity =>
        {
            entity.HasKey(e => e.IdAdherent).HasName("PK__Adherent__3C69BB1F9208267B");

            entity.HasIndex(e => e.Matricule, "UQ__Adherent__0FB9FB437A744062").IsUnique();

            entity.Property(e => e.DateInscription).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Matricule).HasMaxLength(20);
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.PhotoPath).HasMaxLength(255);
            entity.Property(e => e.Prenom).HasMaxLength(50);
            entity.Property(e => e.Sexe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Telephone).HasMaxLength(20);
        });

        modelBuilder.Entity<Coach>(entity =>
        {
            entity.HasKey(e => e.IdCoach).HasName("PK__Coachs__D1734933CA28282F");

            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.Prenom).HasMaxLength(50);
            entity.Property(e => e.Specialite).HasMaxLength(50);
            entity.Property(e => e.Telephone).HasMaxLength(20);
        });

        modelBuilder.Entity<Contrat>(entity =>
        {
            entity.HasKey(e => e.IdContrat).HasName("PK__Contrats__253DE8F15DDA7065");

            entity.Property(e => e.EstActif).HasDefaultValue(true);

            entity.HasOne(d => d.IdAdherentNavigation).WithMany(p => p.Contrats)
                .HasForeignKey(d => d.IdAdherent)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Contrats__IdAdhe__38996AB5");

            entity.HasOne(d => d.IdTypeAbonnementNavigation).WithMany(p => p.Contrats)
                .HasForeignKey(d => d.IdTypeAbonnement)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Contrats__IdType__398D8EEE");
        });

        modelBuilder.Entity<Paiement>(entity =>
        {
            entity.HasKey(e => e.IdPaiement).HasName("PK__Paiement__E3D630D3A2176985");

            entity.Property(e => e.Commentaire).HasMaxLength(200);
            entity.Property(e => e.DatePaiement)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Montant).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.MoyenPaiement).HasMaxLength(50);

            entity.HasOne(d => d.IdContratNavigation).WithMany(p => p.Paiements)
                .HasForeignKey(d => d.IdContrat)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Paiements__IdCon__3D5E1FD2");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole).HasName("PK__Roles__B4369054D54C02AC");

            entity.Property(e => e.Libelle).HasMaxLength(50);
        });

        modelBuilder.Entity<Seance>(entity =>
        {
            entity.HasKey(e => e.IdSeance).HasName("PK__Seances__3BE0833CA81C6763");

            entity.Property(e => e.JourSemaine).HasMaxLength(15);
            entity.Property(e => e.Salle).HasMaxLength(50);

            entity.HasOne(d => d.IdActiviteNavigation).WithMany(p => p.Seances)
                .HasForeignKey(d => d.IdActivite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Seances__IdActiv__2F10007B");

            entity.HasOne(d => d.IdCoachNavigation).WithMany(p => p.Seances)
                .HasForeignKey(d => d.IdCoach)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Seances__IdCoach__2E1BDC42");
        });

        modelBuilder.Entity<TypesAbonnement>(entity =>
        {
            entity.HasKey(e => e.IdTypeAbonnement).HasName("PK__TypesAbo__45C0FA48B63AA593");

            entity.ToTable("TypesAbonnement");

            entity.Property(e => e.Libelle).HasMaxLength(100);
            entity.Property(e => e.PrixMensuel).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.IdUtilisateur).HasName("PK__Utilisat__45A4C157D003196A");

            entity.HasIndex(e => e.Email, "UQ__Utilisat__A9D105341E147B18").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.MotDePasse).HasMaxLength(255);
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.Prenom).HasMaxLength(50);

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Utilisateurs)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Utilisate__IdRol__276EDEB3");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
