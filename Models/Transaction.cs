using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.Models
{
    internal class Transaction
    {
        [Key]
        public int Id { get; set; }
        public string? Description { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime? Date { get; set; }
        public int Amount { get; set; }
        [ForeignKey("Airline")]
        public int Trans_Id { get; set; }
        [InverseProperty(nameof(Airline.transactions))]
        public Airline? Airline { get; set; } = null;
    }
}
