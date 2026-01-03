using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionSalleSport_Web.Models
{
    public partial class Adherent
    {
        [Key]
        public int IdAdherent { get; set; }

        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;
        public string? Email { get; set; }
        public string? Telephone { get; set; }

        // --- RESTAURATION DES ANCIENS CHAMPS (Pour corriger vos erreurs) ---
        public string? Matricule { get; set; }
        public string? PhotoPath { get; set; }
        public string? Sexe { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateNaissance { get; set; } // Celui-ci manquait !

        // --- NOUVEAU CHAMP ---
        public string? Adresse { get; set; }

        public DateTime DateInscription { get; set; } = DateTime.Now;

        public virtual ICollection<Contrat> Contrats { get; set; } = new List<Contrat>();
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}