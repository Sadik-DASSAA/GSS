using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionSalleSport_Web.Models
{
    public partial class Coach
    {
        [Key]
        public int IdCoach { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string? Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        public string? Prenom { get; set; }

        public string? Telephone { get; set; }

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress]
        public string? Email { get; set; }

        public string? Specialite { get; set; }

        public string? Photo { get; set; }

        // ✅ NOUVEAU : Ce champ sert juste pour le formulaire de création
        [NotMapped]
        public string? MotDePasseTemporaire { get; set; }

        public virtual ICollection<Seance> Seances { get; set; } = new List<Seance>();
    }
}