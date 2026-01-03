using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionSalleSport_Web.Models
{
    public partial class TypesAbonnement
    {
        public TypesAbonnement()
        {
            Contrats = new HashSet<Contrat>();
        }

        [Key]
        public int IdTypeAbonnement { get; set; }

        [Required(ErrorMessage = "Le libellé est obligatoire")]
        [Display(Name = "Nom de l'offre")]
        public string Libelle { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Prix Mensuel (DH)")]
        public decimal PrixMensuel { get; set; }

        [Display(Name = "Engagement (Mois)")]
        public int NbMoisEngagement { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Prix { get; set; }

        // ✅ AJOUT : Cette propriété manquait et causait l'erreur rouge CS1061
        [Display(Name = "Durée (Mois)")]
        public int DureeMois { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }

        public virtual ICollection<Contrat> Contrats { get; set; }
    }
}