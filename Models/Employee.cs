using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.Models
{
    internal class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Position { get; set; }
        public int Year { get; set; }
        [Range(1,12)]
        public int Month { get; set; }
        [Range(1, 30)]
        public int Day { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        [InverseProperty(nameof(Employee_Qualifications.Employee))]
        public ICollection<Employee_Qualifications> Qualifications { get; set; } = new List<Employee_Qualifications>();
        [ForeignKey("Airline")]
        public int AirlineId { get; set; }
        [InverseProperty(nameof(Airline.employees))]
        public Airline? Airline { get; set; } = null;
    }
}
