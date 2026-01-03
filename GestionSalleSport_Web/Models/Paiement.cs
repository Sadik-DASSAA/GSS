using System;
using System.Collections.Generic;

namespace GestionSalleSport_Web.Models;

public partial class Paiement
{
    public int IdPaiement { get; set; }

    public int IdContrat { get; set; }

    public DateTime? DatePaiement { get; set; }

    public decimal Montant { get; set; }

    public string? MoyenPaiement { get; set; }

    public string? Commentaire { get; set; }

    public virtual Contrat IdContratNavigation { get; set; } = null!;
}
