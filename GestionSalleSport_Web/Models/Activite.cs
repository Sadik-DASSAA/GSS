using System;
using System.Collections.Generic;

namespace GestionSalleSport_Web.Models;

public partial class Activite
{
    public int IdActivite { get; set; }

    // ✅ CORRECTION ICI : Ajout du '?' pour accepter les valeurs NULL de la base de données
    public string? NomActivite { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Seance> Seances { get; set; } = new List<Seance>();
}