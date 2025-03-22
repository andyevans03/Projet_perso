using System;
using System.Collections.Generic;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class Contact
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string AdresseMail { get; set; } = null!;

    public string Telephone { get; set; } = null!;

    public string Message { get; set; } = null!;

    public DateTime? DateCreation { get; set; }
}
