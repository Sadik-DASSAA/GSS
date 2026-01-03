using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionSalleSport_Web.Models
{
    public partial class Reservation
    {
        [Key]
        public int IdReservation { get; set; }

        [Display(Name = "Date d'inscription")]
        public DateTime DateReservation { get; set; } = DateTime.Now;

        // ✅ NOUVEAU CHAMP : Pour la gestion des présences
        [Display(Name = "Présent ?")]
        public bool EstPresent { get; set; }

        public int IdAdherent { get; set; }
        public int IdSeance { get; set; }

        [ForeignKey("IdAdherent")]
        public virtual Adherent? IdAdherentNavigation { get; set; }

        [ForeignKey("IdSeance")]
        public virtual Seance? IdSeanceNavigation { get; set; }
    }
}