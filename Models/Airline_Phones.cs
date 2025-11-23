using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.Models
{
    internal class Airline_Phones
    {
        public int Airline_Id { get; set; }
        [InverseProperty(nameof(Airline.Phones))]
        public Airline? Airline { get; set; } = null;
        public string? Phones { get; set; }
    }
}
