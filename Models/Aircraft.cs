using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.Models
{
    internal class Aircraft
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Model { get; set; }
        public int Capacity { get; set; }
        public Crew? Crew { get; set; } = null;

        [ForeignKey("Airline")]
        public int Airline_Id { get; set; }
        public Airline? Airline { get; set; } = null;

        [InverseProperty(nameof(AircraftRoute.Aircraft))]
        public ICollection<AircraftRoute> aircraftroute { get; set; } = new List<AircraftRoute>();
    }
}
