using System;
using System.Collections.Generic;

namespace GestionSalleSport_Web.Models;

public partial class Utilisateur
{
    public int IdUtilisateur { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MotDePasse { get; set; } = null!;

    public int IdRole { get; set; }
    // C'EST CETTE LIGNE QUI VOUS MANQUE SUREMENT :
    public string Role { get; set; } = null!;

    public virtual Role IdRoleNavigation { get; set; } = null!;
}
