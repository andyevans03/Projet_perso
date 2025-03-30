using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sortie.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixSortieCategoriesDbSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categorie",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    titre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Categori__3213E83FE55A5422", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Contact",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    adresse_mail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    date_creation = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Contact__3213E83F683D487F", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Tag",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    titre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Tag__3213E83F8EF866E7", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateur",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nom = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prenom = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    motDePasse = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    latitude = table.Column<double>(type: "float", nullable: true),
                    longitude = table.Column<double>(type: "float", nullable: true),
                    googlePlaceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    dateDeNaissance = table.Column<DateTime>(type: "date", nullable: false),
                    dateCreation = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dateMaj = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    imageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    genre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    statutUtilisateur = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValueSql: "('Utilisateur')"),
                    dateEmbauche = table.Column<DateTime>(type: "datetime", nullable: true),
                    estSupprime = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Utilisat__3213E83F0ED7410D", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Sortie",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    titre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dateSortie = table.Column<DateTime>(type: "datetime", nullable: false),
                    latitude = table.Column<double>(type: "float", nullable: true),
                    longitude = table.Column<double>(type: "float", nullable: true),
                    googlePlaceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    lieu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    nbrParticipant = table.Column<int>(type: "int", nullable: false),
                    maxParticipant = table.Column<int>(type: "int", nullable: false),
                    dateMaj = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dateCreation = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    imageUrl = table.Column<string>(type: "nvarchar(2083)", maxLength: 2083, nullable: true),
                    image1 = table.Column<string>(type: "nvarchar(2083)", maxLength: 2083, nullable: true),
                    image2 = table.Column<string>(type: "nvarchar(2083)", maxLength: 2083, nullable: true),
                    image3 = table.Column<string>(type: "nvarchar(2083)", maxLength: 2083, nullable: true),
                    image4 = table.Column<string>(type: "nvarchar(2083)", maxLength: 2083, nullable: true),
                    image5 = table.Column<string>(type: "nvarchar(2083)", maxLength: 2083, nullable: true),
                    actif = table.Column<bool>(type: "bit", nullable: false),
                    prix = table.Column<double>(type: "float", nullable: true),
                    statut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValueSql: "('EnAttente')"),
                    statutSortie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    idUtilisateur = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Sortie__3213E83F55BC0BC9", x => x.id);
                    table.ForeignKey(
                        name: "FK_Sortie_Utilisateur",
                        column: x => x.idUtilisateur,
                        principalTable: "Utilisateur",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "CategorieSortie",
                columns: table => new
                {
                    CategoriesId = table.Column<int>(type: "int", nullable: false),
                    IdSortiesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategorieSortie", x => new { x.CategoriesId, x.IdSortiesId });
                    table.ForeignKey(
                        name: "FK_CategorieSortie_Categorie_CategoriesId",
                        column: x => x.CategoriesId,
                        principalTable: "Categorie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategorieSortie_Sortie_IdSortiesId",
                        column: x => x.IdSortiesId,
                        principalTable: "Sortie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Commentaire",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    contenu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dateCreation = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    idUtilisateur = table.Column<int>(type: "int", nullable: false),
                    idSortie = table.Column<int>(type: "int", nullable: false),
                    statutCommentaire = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValueSql: "('Actif')")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Commenta__3213E83F9A216278", x => x.id);
                    table.ForeignKey(
                        name: "FK__Commentai__idSor__567ED357",
                        column: x => x.idSortie,
                        principalTable: "Sortie",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__Commentai__idUti__558AAF1E",
                        column: x => x.idUtilisateur,
                        principalTable: "Utilisateur",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "NoterSortie",
                columns: table => new
                {
                    idSortie = table.Column<int>(type: "int", nullable: false),
                    idUtilisateur = table.Column<int>(type: "int", nullable: false),
                    dateNotation = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    note = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__NoterSor__001DE35CBCD9BF1C", x => new { x.idSortie, x.idUtilisateur });
                    table.ForeignKey(
                        name: "FK__NoterSort__idSor__740F363E",
                        column: x => x.idSortie,
                        principalTable: "Sortie",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__NoterSort__idUti__75035A77",
                        column: x => x.idUtilisateur,
                        principalTable: "Utilisateur",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Participation",
                columns: table => new
                {
                    idUtilisateur = table.Column<int>(type: "int", nullable: false),
                    idSortie = table.Column<int>(type: "int", nullable: false),
                    dateParticipation = table.Column<DateTime>(type: "date", nullable: false),
                    statutParticipation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValueSql: "('En attente')")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Particip__9B3463F75C864404", x => new { x.idUtilisateur, x.idSortie });
                    table.ForeignKey(
                        name: "FK__Participa__idSor__60083D91",
                        column: x => x.idSortie,
                        principalTable: "Sortie",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__Participa__idUti__5F141958",
                        column: x => x.idUtilisateur,
                        principalTable: "Utilisateur",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "SignalementSortie",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    raison = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    dateSignalement = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    idSortie = table.Column<int>(type: "int", nullable: false),
                    idUtilisateur = table.Column<int>(type: "int", nullable: false),
                    statutSignalementSortie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Signalem__3213E83F125E1A19", x => x.id);
                    table.ForeignKey(
                        name: "FK__Signaleme__idSor__6F4A8121",
                        column: x => x.idSortie,
                        principalTable: "Sortie",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__Signaleme__idUti__703EA55A",
                        column: x => x.idUtilisateur,
                        principalTable: "Utilisateur",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "SortieCategorie",
                columns: table => new
                {
                    idCategorie = table.Column<int>(type: "int", nullable: false),
                    idSortie = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__SortieCa__426F9CE635CE8CBC", x => new { x.idCategorie, x.idSortie });
                    table.ForeignKey(
                        name: "FK__SortieCat__idCat__7ABC33CD",
                        column: x => x.idCategorie,
                        principalTable: "Categorie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__SortieCat__idSor__79C80F94",
                        column: x => x.idSortie,
                        principalTable: "Sortie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SortieFavorite",
                columns: table => new
                {
                    idUtilisateur = table.Column<int>(type: "int", nullable: false),
                    idSortie = table.Column<int>(type: "int", nullable: false),
                    dateLike = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__SortieFa__9B3463F7C063E34C", x => new { x.idUtilisateur, x.idSortie });
                    table.ForeignKey(
                        name: "FK__SortieFav__idSor__6A85CC04",
                        column: x => x.idSortie,
                        principalTable: "Sortie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__SortieFav__idUti__6991A7CB",
                        column: x => x.idUtilisateur,
                        principalTable: "Utilisateur",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SortieTag",
                columns: table => new
                {
                    idSortie = table.Column<int>(type: "int", nullable: false),
                    idTag = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__SortieTa__150B7036B26FFE96", x => new { x.idSortie, x.idTag });
                    table.ForeignKey(
                        name: "FK__SortieTag__idSor__64CCF2AE",
                        column: x => x.idSortie,
                        principalTable: "Sortie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__SortieTag__idTag__65C116E7",
                        column: x => x.idTag,
                        principalTable: "Tag",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SignalementCommentaire",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    raison = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    date = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    idCommentaire = table.Column<int>(type: "int", nullable: false),
                    idUtilisateur = table.Column<int>(type: "int", nullable: false),
                    statutSignalementCommentaire = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Signalem__3213E83F071BFF15", x => x.id);
                    table.ForeignKey(
                        name: "FK__Signaleme__idCom__5B438874",
                        column: x => x.idCommentaire,
                        principalTable: "Commentaire",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Signaleme__idUti__5C37ACAD",
                        column: x => x.idUtilisateur,
                        principalTable: "Utilisateur",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategorieSortie_IdSortiesId",
                table: "CategorieSortie",
                column: "IdSortiesId");

            migrationBuilder.CreateIndex(
                name: "IX_Commentaire_idSortie",
                table: "Commentaire",
                column: "idSortie");

            migrationBuilder.CreateIndex(
                name: "IX_Commentaire_idUtilisateur",
                table: "Commentaire",
                column: "idUtilisateur");

            migrationBuilder.CreateIndex(
                name: "UQ__Contact__10F4DE9671FB7D3E",
                table: "Contact",
                column: "adresse_mail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NoterSortie_idUtilisateur",
                table: "NoterSortie",
                column: "idUtilisateur");

            migrationBuilder.CreateIndex(
                name: "IX_Participation_idSortie",
                table: "Participation",
                column: "idSortie");

            migrationBuilder.CreateIndex(
                name: "IX_SignalementCommentaire_idCommentaire",
                table: "SignalementCommentaire",
                column: "idCommentaire");

            migrationBuilder.CreateIndex(
                name: "IX_SignalementCommentaire_idUtilisateur",
                table: "SignalementCommentaire",
                column: "idUtilisateur");

            migrationBuilder.CreateIndex(
                name: "IX_SignalementSortie_idSortie",
                table: "SignalementSortie",
                column: "idSortie");

            migrationBuilder.CreateIndex(
                name: "IX_SignalementSortie_idUtilisateur",
                table: "SignalementSortie",
                column: "idUtilisateur");

            migrationBuilder.CreateIndex(
                name: "IX_Sortie_idUtilisateur",
                table: "Sortie",
                column: "idUtilisateur");

            migrationBuilder.CreateIndex(
                name: "IX_SortieCategorie_idSortie",
                table: "SortieCategorie",
                column: "idSortie");

            migrationBuilder.CreateIndex(
                name: "IX_SortieFavorite_idSortie",
                table: "SortieFavorite",
                column: "idSortie");

            migrationBuilder.CreateIndex(
                name: "IX_SortieTag_idTag",
                table: "SortieTag",
                column: "idTag");

            migrationBuilder.CreateIndex(
                name: "UQ__Utilisat__AB6E61643F6CC15F",
                table: "Utilisateur",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategorieSortie");

            migrationBuilder.DropTable(
                name: "Contact");

            migrationBuilder.DropTable(
                name: "NoterSortie");

            migrationBuilder.DropTable(
                name: "Participation");

            migrationBuilder.DropTable(
                name: "SignalementCommentaire");

            migrationBuilder.DropTable(
                name: "SignalementSortie");

            migrationBuilder.DropTable(
                name: "SortieCategorie");

            migrationBuilder.DropTable(
                name: "SortieFavorite");

            migrationBuilder.DropTable(
                name: "SortieTag");

            migrationBuilder.DropTable(
                name: "Commentaire");

            migrationBuilder.DropTable(
                name: "Categorie");

            migrationBuilder.DropTable(
                name: "Tag");

            migrationBuilder.DropTable(
                name: "Sortie");

            migrationBuilder.DropTable(
                name: "Utilisateur");
        }
    }
}
