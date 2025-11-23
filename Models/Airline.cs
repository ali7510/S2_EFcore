using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using S2_EFcore.Models;

namespace S2_EFcore.Models
{
    internal class Airline
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Contact_Person { get; set; }
        public string? Address { get; set; }
        [InverseProperty(nameof(Airline_Phones.Airline))]
        public ICollection<Airline_Phones> Phones { get; set; } = new List<Airline_Phones>();
        public ICollection<Aircraft> Aircraft { get; set; } = new List<Aircraft>();
        [InverseProperty(nameof(Employee.Airline))]
        public ICollection<Employee> employees { get; set; } = new List<Employee>();
        [InverseProperty(nameof(Transaction.Airline))]
        public ICollection<Transaction> transactions { get; set; } = new List<Transaction>();
    }
}
