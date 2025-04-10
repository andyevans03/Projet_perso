using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class M1i2425DbContext : DbContext
{
    public M1i2425DbContext()
    {
    }

    public M1i2425DbContext(DbContextOptions<M1i2425DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categorie> Categories { get; set; }

    public virtual DbSet<Commentaire> Commentaires { get; set; }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<Interest> Interests { get; set; }

    public virtual DbSet<NoterSortie> NoterSorties { get; set; }

    public virtual DbSet<Participation> Participations { get; set; }

    public virtual DbSet<SignalementCommentaire> SignalementCommentaires { get; set; }

    public virtual DbSet<SignalementSortie> SignalementSorties { get; set; }

    public virtual DbSet<Sortie> Sorties { get; set; }

    public virtual DbSet<SortieFavorite> SortieFavorites { get; set; }

    public virtual DbSet<Tag> Tags { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=serveurueve.database.windows.net;Database=M1I2425-DB;User ID=adminueve;Password=Ueve@2024");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categorie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3213E83FE55A5422");

            entity.ToTable("Categorie");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.Titre)
                .HasMaxLength(50)
                .HasColumnName("titre");

            entity.HasMany(d => d.IdSorties).WithMany(p => p.Categories)
                .UsingEntity<Dictionary<string, object>>(
                    "SortieCategorie",
                    r => r.HasOne<Sortie>().WithMany()
                        .HasForeignKey("IdSortie")
                        .HasConstraintName("FK__SortieCat__idSor__79C80F94"),
                    l => l.HasOne<Categorie>().WithMany()
                        .HasForeignKey("IdCategorie")
                        .HasConstraintName("FK__SortieCat__idCat__7ABC33CD"),
                    j =>
                    {
                        j.HasKey("IdCategorie", "IdSortie").HasName("PK__SortieCa__426F9CE635CE8CBC");
                        j.ToTable("SortieCategorie");
                        j.IndexerProperty<int>("IdCategorie").HasColumnName("idCategorie");
                        j.IndexerProperty<int>("IdSortie").HasColumnName("idSortie");
                    });
        });

        modelBuilder.Entity<Commentaire>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Commenta__3213E83F9A216278");

            entity.ToTable("Commentaire");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Contenu).HasColumnName("contenu");
            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateCreation");
            entity.Property(e => e.IdSortie).HasColumnName("idSortie");
            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.StatutCommentaire)
                .HasMaxLength(50)
                .HasDefaultValueSql("('Actif')")
                .HasColumnName("statutCommentaire");

            entity.HasOne(d => d.IdSortieNavigation).WithMany(p => p.Commentaires)
                .HasForeignKey(d => d.IdSortie)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Commentai__idSor__567ED357");

            entity.HasOne(d => d.IdUtilisateurNavigation).WithMany(p => p.Commentaires)
                .HasForeignKey(d => d.IdUtilisateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Commentai__idUti__558AAF1E");
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Contact__3213E83F683D487F");

            entity.ToTable("Contact");

            entity.HasIndex(e => e.AdresseMail, "UQ__Contact__10F4DE9671FB7D3E").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AdresseMail)
                .HasMaxLength(255)
                .HasColumnName("adresse_mail");
            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("date_creation");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(100)
                .HasColumnName("prenom");
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .HasColumnName("telephone");
        });

        modelBuilder.Entity<Interest>(entity =>
        {
            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<NoterSortie>(entity =>
        {
            entity.HasKey(e => new { e.IdSortie, e.IdUtilisateur }).HasName("PK__NoterSor__001DE35CBCD9BF1C");

            entity.ToTable("NoterSortie");

            entity.Property(e => e.IdSortie).HasColumnName("idSortie");
            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.DateNotation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateNotation");
            entity.Property(e => e.Note).HasColumnName("note");

            entity.HasOne(d => d.IdSortieNavigation).WithMany(p => p.NoterSorties)
                .HasForeignKey(d => d.IdSortie)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NoterSort__idSor__740F363E");

            entity.HasOne(d => d.IdUtilisateurNavigation).WithMany(p => p.NoterSorties)
                .HasForeignKey(d => d.IdUtilisateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NoterSort__idUti__75035A77");
        });

        modelBuilder.Entity<Participation>(entity =>
        {
            entity.HasKey(e => new { e.IdUtilisateur, e.IdSortie }).HasName("PK__Particip__9B3463F75C864404");

            entity.ToTable("Participation");

            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.IdSortie).HasColumnName("idSortie");
            entity.Property(e => e.DateParticipation)
                .HasColumnType("date")
                .HasColumnName("dateParticipation");
            entity.Property(e => e.StatutParticipation)
                .HasMaxLength(50)
                .HasDefaultValueSql("('En attente')")
                .HasColumnName("statutParticipation");

            entity.HasOne(d => d.IdSortieNavigation).WithMany(p => p.Participations)
                .HasForeignKey(d => d.IdSortie)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__idSor__60083D91");

            entity.HasOne(d => d.IdUtilisateurNavigation).WithMany(p => p.Participations)
                .HasForeignKey(d => d.IdUtilisateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__idUti__5F141958");
        });

        modelBuilder.Entity<SignalementCommentaire>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Signalem__3213E83F071BFF15");

            entity.ToTable("SignalementCommentaire");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("date");
            entity.Property(e => e.IdCommentaire).HasColumnName("idCommentaire");
            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.Raison).HasColumnName("raison");
            entity.Property(e => e.StatutSignalementCommentaire)
                .HasMaxLength(50)
                .HasColumnName("statutSignalementCommentaire");

            entity.HasOne(d => d.IdCommentaireNavigation).WithMany(p => p.SignalementCommentaires)
                .HasForeignKey(d => d.IdCommentaire)
                .HasConstraintName("FK__Signaleme__idCom__5B438874");

            entity.HasOne(d => d.IdUtilisateurNavigation).WithMany(p => p.SignalementCommentaires)
                .HasForeignKey(d => d.IdUtilisateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Signaleme__idUti__5C37ACAD");
        });

        modelBuilder.Entity<SignalementSortie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Signalem__3213E83F125E1A19");

            entity.ToTable("SignalementSortie");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateSignalement)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateSignalement");
            entity.Property(e => e.IdSortie).HasColumnName("idSortie");
            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.Raison)
                .HasMaxLength(255)
                .HasColumnName("raison");
            entity.Property(e => e.StatutSignalementSortie)
                .HasMaxLength(50)
                .HasColumnName("statutSignalementSortie");

            entity.HasOne(d => d.IdSortieNavigation).WithMany(p => p.SignalementSorties)
                .HasForeignKey(d => d.IdSortie)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Signaleme__idSor__6F4A8121");

            entity.HasOne(d => d.IdUtilisateurNavigation).WithMany(p => p.SignalementSorties)
                .HasForeignKey(d => d.IdUtilisateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Signaleme__idUti__703EA55A");
        });

        modelBuilder.Entity<Sortie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sortie__3213E83F55BC0BC9");

            entity.ToTable("Sortie");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Actif).HasColumnName("actif");
            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateCreation");
            entity.Property(e => e.DateMaj)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateMaj");
            entity.Property(e => e.DateSortie)
                .HasColumnType("datetime")
                .HasColumnName("dateSortie");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.GooglePlaceId)
                .HasMaxLength(255)
                .HasColumnName("googlePlaceId");
            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.Image1)
                .HasMaxLength(2083)
                .HasColumnName("image1");
            entity.Property(e => e.Image2)
                .HasMaxLength(2083)
                .HasColumnName("image2");
            entity.Property(e => e.Image3)
                .HasMaxLength(2083)
                .HasColumnName("image3");
            entity.Property(e => e.Image4)
                .HasMaxLength(2083)
                .HasColumnName("image4");
            entity.Property(e => e.Image5)
                .HasMaxLength(2083)
                .HasColumnName("image5");
            entity.Property(e => e.ImageUrl)
                .IsUnicode(false)
                .HasColumnName("imageUrl");
            entity.Property(e => e.Latitude).HasColumnName("latitude");
            entity.Property(e => e.Lieu)
                .HasMaxLength(255)
                .HasColumnName("lieu");
            entity.Property(e => e.Longitude).HasColumnName("longitude");
            entity.Property(e => e.MaxParticipant).HasColumnName("maxParticipant");
            entity.Property(e => e.NbrParticipant).HasColumnName("nbrParticipant");
            entity.Property(e => e.Prix).HasColumnName("prix");
            entity.Property(e => e.Statut)
                .HasMaxLength(50)
                .HasDefaultValueSql("('EnAttente')")
                .HasColumnName("statut");
            entity.Property(e => e.StatutSortie)
                .HasMaxLength(50)
                .HasColumnName("statutSortie");
            entity.Property(e => e.Titre)
                .HasMaxLength(255)
                .HasColumnName("titre");

            entity.HasOne(d => d.IdUtilisateurNavigation).WithMany(p => p.Sorties)
                .HasForeignKey(d => d.IdUtilisateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sortie_Utilisateur");

            entity.HasMany(d => d.Tags).WithMany(p => p.IdSorties)
                .UsingEntity<Dictionary<string, object>>(
                    "SortieTag",
                    r => r.HasOne<Tag>().WithMany()
                        .HasForeignKey("IdTag")
                        .HasConstraintName("FK__SortieTag__idTag__65C116E7"),
                    l => l.HasOne<Sortie>().WithMany()
                        .HasForeignKey("IdSortie")
                        .HasConstraintName("FK__SortieTag__idSor__64CCF2AE"),
                    j =>
                    {
                        j.HasKey("IdSortie", "IdTag").HasName("PK__SortieTa__150B7036B26FFE96");
                        j.ToTable("SortieTag");
                        j.IndexerProperty<int>("IdSortie").HasColumnName("idSortie");
                        j.IndexerProperty<int>("IdTag").HasColumnName("idTag");
                    });
        });

        modelBuilder.Entity<SortieFavorite>(entity =>
        {
            entity.HasKey(e => new { e.IdUtilisateur, e.IdSortie }).HasName("PK__SortieFa__9B3463F7C063E34C");

            entity.ToTable("SortieFavorite");

            entity.Property(e => e.IdUtilisateur).HasColumnName("idUtilisateur");
            entity.Property(e => e.IdSortie).HasColumnName("idSortie");
            entity.Property(e => e.DateLike)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateLike");

            entity.HasOne(d => d.IdSortieNavigation).WithMany(p => p.SortieFavorites)
                .HasForeignKey(d => d.IdSortie)
                .HasConstraintName("FK__SortieFav__idSor__6A85CC04");

            entity.HasOne(d => d.IdUtilisateurNavigation).WithMany(p => p.SortieFavorites)
                .HasForeignKey(d => d.IdUtilisateur)
                .HasConstraintName("FK__SortieFav__idUti__6991A7CB");
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tag__3213E83F8EF866E7");

            entity.ToTable("Tag");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Titre)
                .HasMaxLength(255)
                .HasColumnName("titre");
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Utilisat__3213E83F0ED7410D");

            entity.ToTable("Utilisateur");

            entity.HasIndex(e => e.Email, "UQ__Utilisat__AB6E61643F6CC15F").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AdressePostale)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("adressePostale");
            entity.Property(e => e.CP)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("cP");
            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateCreation");
            entity.Property(e => e.DateDeNaissance)
                .HasColumnType("date")
                .HasColumnName("dateDeNaissance");
            entity.Property(e => e.DateEmbauche)
                .HasColumnType("datetime")
                .HasColumnName("dateEmbauche");
            entity.Property(e => e.DateMaj)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateMaj");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.EstSupprime).HasColumnName("estSupprime");
            entity.Property(e => e.Genre)
                .HasMaxLength(50)
                .HasColumnName("genre");
            entity.Property(e => e.GooglePlaceId)
                .HasMaxLength(255)
                .HasColumnName("googlePlaceId");
            entity.Property(e => e.ImageUrl).HasColumnName("imageUrl");
            entity.Property(e => e.Latitude).HasColumnName("latitude");
            entity.Property(e => e.Longitude).HasColumnName("longitude");
            entity.Property(e => e.MotDePasse)
                .HasMaxLength(255)
                .HasColumnName("motDePasse");
            entity.Property(e => e.Nom)
                .HasMaxLength(255)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(255)
                .HasColumnName("prenom");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValueSql("('Utilisateur')");
            entity.Property(e => e.StatutUtilisateur)
                .HasMaxLength(50)
                .HasDefaultValueSql("('Utilisateur')")
                .HasColumnName("statutUtilisateur");
            entity.Property(e => e.Telephone)
                .HasMaxLength(25)
                .IsFixedLength()
                .HasColumnName("telephone");

            entity.HasMany(d => d.Interests).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserInterest",
                    r => r.HasOne<Interest>().WithMany()
                        .HasForeignKey("InterestId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__user_inte__inter__3C89F72A"),
                    l => l.HasOne<Utilisateur>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__user_inte__user___3B95D2F1"),
                    j =>
                    {
                        j.HasKey("UserId", "InterestId").HasName("PK__user_int__794B96F5469CFA1C");
                        j.ToTable("user_interests");
                        j.IndexerProperty<int>("UserId").HasColumnName("user_id");
                        j.IndexerProperty<int>("InterestId").HasColumnName("interest_id");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
