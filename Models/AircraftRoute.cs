using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.Models
{
    [PrimaryKey("RouteId", "AircraftId")]
    internal class AircraftRoute
    {
        [ForeignKey("Route")]
        public int RouteId { get; set; }
        [ForeignKey("Aircraft")]
        public int AircraftId { get; set; }
        public int NumOfPassengers { get; set; }
        [Column(TypeName ="decimal(18,2)")]
        public decimal Price { get; set; }
        [Column(TypeName = "DateTime")]
        public DateTime? Departure { get; set; }
        [Column(TypeName = "DateTime")]
        public DateTime? Arrival { get; set; }
        [Column(TypeName = "Time")]
        public TimeSpan? Duration { get; set; }
        [InverseProperty(nameof(Route.aircraftRoutes))]
        public Route? Route { get; set; } = null;
        [InverseProperty(nameof(Aircraft.aircraftroute))]
        public Aircraft? Aircraft { get; set; } = null;
    }
}
