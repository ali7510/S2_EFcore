using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.Models
{
    internal class Route
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Origin { get; set; }
        [Required]
        public string? Destination { get; set; }
        public string? Classification { get; set; }
        [Column(TypeName ="decimal(18,2)")]
        [Required]
        public decimal Distance { get; set; }
        [InverseProperty(nameof(AircraftRoute.Route))]
        public ICollection<AircraftRoute> aircraftRoutes { get; set; } = new List<AircraftRoute>();
    }
}
