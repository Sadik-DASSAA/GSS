using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionSalleSport_Web.Models
{
    public partial class Seance
    {
        [Key]
        public int IdSeance { get; set; }

        public string JourSemaine { get; set; } = null!;
        public TimeSpan HeureDebut { get; set; }

        // ✅ RE-AJOUTÉ : Indispensable car vos Vues l'utilisent
        public TimeSpan HeureFin { get; set; }

        public int IdActivite { get; set; }
        public int IdCoach { get; set; }

        // ✅ NOUVEAUX CHAMPS
        public string? Salle { get; set; }
        public int CapaciteMax { get; set; } = 20;

        public virtual Activite? IdActiviteNavigation { get; set; }
        public virtual Coach? IdCoachNavigation { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}