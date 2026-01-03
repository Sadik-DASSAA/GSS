using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionSalleSport_Web.Models
{
    public partial class Contrat
    {
        [Key]
        public int IdContrat { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire")]
        [Display(Name = "Date de début")]
        [DataType(DataType.Date)]
        public DateTime DateDebut { get; set; }

        [Required(ErrorMessage = "La date de fin est obligatoire")]
        [Display(Name = "Date de fin prévue")]
        [DataType(DataType.Date)]
        public DateTime DateFinPrevue { get; set; }

        [NotMapped]
        public DateTime DateFin
        {
            get => DateFinPrevue;
            set => DateFinPrevue = value;
        }
        public bool? EstActif { get; set; }

        [Required(ErrorMessage = "Le montant est obligatoire")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Montant { get; set; }

        [Required]
        public int IdAdherent { get; set; }

        [Required]
        public int IdTypeAbonnement { get; set; }

        [ForeignKey("IdAdherent")]
        public virtual Adherent? IdAdherentNavigation { get; set; }

        [ForeignKey("IdTypeAbonnement")]
        public virtual TypesAbonnement? IdTypeAbonnementNavigation { get; set; }

        public virtual ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
    }
}