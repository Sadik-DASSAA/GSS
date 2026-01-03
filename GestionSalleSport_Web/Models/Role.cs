using System;
using System.Collections.Generic;

namespace GestionSalleSport_Web.Models;

public partial class Role
{
    public int IdRole { get; set; }

    public string Libelle { get; set; } = null!;

    public virtual ICollection<Utilisateur> Utilisateurs { get; set; } = new List<Utilisateur>();
}
