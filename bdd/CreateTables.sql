CREATE TABLE Utilisateur (
    id INT PRIMARY KEY IDENTITY(1,1),
    nom NVARCHAR(255) NOT NULL,
    prenom NVARCHAR(255) NOT NULL,
    email NVARCHAR(255) UNIQUE NOT NULL,
    motDePasse NVARCHAR(255) NOT NULL,
    latitude FLOAT NULL,
    longitude FLOAT NULL,
    googlePlaceId NVARCHAR(255) NULL,
    dateDeNaissance DATE NOT NULL,
    dateCreation DATETIME DEFAULT GETDATE(),
    dateMaj DATETIME DEFAULT GETDATE(),
    dateEmbauche DATETIME,
    imageUrl NVARCHAR(500) NULL,
    genre NVARCHAR(50) NOT NULL 
        CONSTRAINT CK_Utilisateur_Genre CHECK (genre IN ('Homme', 'Femme', 'Non binaire')),
    statutUtilisateur NVARCHAR(50) NOT NULL DEFAULT 'Utilisateur' 
        CONSTRAINT CK_StatutUtilisateur CHECK (statutUtilisateur IN ('Utilisateur', 'Modérateur', 'Administrateur', 'Bloqué', 'Archivé'))
);

CREATE TABLE Sortie (
    id INT PRIMARY KEY IDENTITY(1,1),
    idUtilisateur INT NOT NULL,
    titre NVARCHAR(255) NOT NULL,
    description NVARCHAR(MAX) NULL,
    dateSortie DATETIME NOT NULL,
    latitude FLOAT NULL,
    longitude FLOAT NULL,
    googlePlaceId NVARCHAR(255) NULL,
    lieu NVARCHAR(255) NOT NULL,
    nbrParticipant INT NOT NULL,
    maxParticipant INT NOT NULL,
    dateMaj DATETIME DEFAULT GETDATE(), 
    dateCreation DATETIME DEFAULT GETDATE(), 
    imageUrl NVARCHAR(2083) NULL,
    image1 NVARCHAR(2083) NULL,
    image2 NVARCHAR(2083) NULL,
    image3 NVARCHAR(2083) NULL,
    image4 NVARCHAR(2083) NULL,
    image5 NVARCHAR(2083) NULL,
    actif BIT NOT NULL, 
    prix FLOAT NULL,
    statut NVARCHAR(50) NOT NULL DEFAULT 'EnAttente',
    statutSortie NVARCHAR(50) NOT NULL 
        CONSTRAINT CK_StatutSortie CHECK (statutSortie IN ('Publié', 'En Attente', 'Refusé', 'Archivé', 'Brouillon')),
    FOREIGN KEY (idUtilisateur) REFERENCES Utilisateur(id)
);

CREATE TABLE Commentaire (
    id INT PRIMARY KEY IDENTITY(1,1),
    contenu NVARCHAR(MAX) NOT NULL, 
    dateCreation DATETIME DEFAULT GETDATE(),
    idUtilisateur INT NOT NULL,
    idSortie INT NOT NULL,
    statutCommentaire NVARCHAR(50) NOT NULL DEFAULT 'Actif' 
        CONSTRAINT CK_StatutCommentaire CHECK (statutCommentaire IN ('Actif', 'Supprimé')),
    FOREIGN KEY (idUtilisateur) REFERENCES Utilisateur(id),
    FOREIGN KEY (idSortie) REFERENCES Sortie(id),

);

CREATE TABLE SignalementCommentaire (
    id INT PRIMARY KEY IDENTITY(1,1),
    raison NVARCHAR(MAX) NOT NULL,
    date DATETIME DEFAULT GETDATE(),
    idCommentaire INT NOT NULL,
    idUtilisateur INT NOT NULL,
    statutSignalementCommentaire NVARCHAR(50) NOT NULL 
        CONSTRAINT CK_StatutSignalementCommentaire CHECK (statutSignalementCommentaire IN ('En attente', 'Résolu', 'Archivé')),
    FOREIGN KEY (idCommentaire) REFERENCES Commentaire(id) ON DELETE CASCADE,
    FOREIGN KEY (idUtilisateur) REFERENCES Utilisateur(id)
);

CREATE TABLE Participation (
    idUtilisateur INT NOT NULL,
    idSortie INT NOT NULL,
    dateParticipation DATE NOT NULL,
    statutParticipation NVARCHAR(50) NOT NULL DEFAULT 'En attente' 
        CONSTRAINT CK_StatutParticipation CHECK (statutParticipation IN ('En attente', 'Validé', 'Refusé', 'Supprimé')),
    PRIMARY KEY (idUtilisateur, idSortie),
    FOREIGN KEY (idUtilisateur) REFERENCES Utilisateur(id),
    FOREIGN KEY (idSortie) REFERENCES Sortie(id)
);

CREATE TABLE Tag (
    id INT PRIMARY KEY IDENTITY(1,1),
    titre NVARCHAR(255) NOT NULL
);

CREATE TABLE SortieTag (
    idSortie INT NOT NULL,
    idTag INT NOT NULL,
    PRIMARY KEY (idSortie, idTag),
    FOREIGN KEY (idSortie) REFERENCES Sortie(id) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (idTag) REFERENCES Tag(id) ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE SortieFavorite (
    idUtilisateur INT NOT NULL,
    idSortie INT NOT NULL,
    dateLike DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (idUtilisateur, idSortie),
    FOREIGN KEY (idUtilisateur) REFERENCES Utilisateur(id) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (idSortie) REFERENCES Sortie(id) ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE SignalementSortie (
    id INT PRIMARY KEY IDENTITY(1,1),
    raison NVARCHAR(255) NOT NULL,
    dateSignalement DATETIME DEFAULT GETDATE(),
    idSortie INT NOT NULL,
    idUtilisateur INT NOT NULL,
    statutSignalementSortie NVARCHAR(50) NOT NULL 
        CONSTRAINT CK_StatutSignalementSortie CHECK (statutSignalementSortie IN ('En attente', 'Résolu', 'Archivé')),
    FOREIGN KEY (idSortie) REFERENCES Sortie(id),
    FOREIGN KEY (idUtilisateur) REFERENCES Utilisateur(id)
);

CREATE TABLE NoterSortie (
    idSortie INT NOT NULL,
    idUtilisateur INT NOT NULL,
    dateNotation DATETIME DEFAULT GETDATE(),
    note INT NOT NULL,
    PRIMARY KEY (idSortie, idUtilisateur),
    FOREIGN KEY (idSortie) REFERENCES Sortie(id),
    FOREIGN KEY (idUtilisateur) REFERENCES Utilisateur(id)
);

CREATE TABLE Categorie (
    id INT PRIMARY KEY IDENTITY(1,1),
    titre NVARCHAR(50) NOT NULL
);

CREATE TABLE SortieCategorie (
    idSortie INT NOT NULL, 
    idCategorie INT NOT NULL,
    PRIMARY KEY (idCategorie, idSortie),
    FOREIGN KEY (idSortie) REFERENCES Sortie(id) ON DELETE CASCADE, 
    FOREIGN KEY (idCategorie) REFERENCES Categorie(id) ON DELETE CASCADE
);
