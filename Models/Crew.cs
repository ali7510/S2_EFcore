using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.Models
{
    [PrimaryKey("Aircraft_Id", "Maj_Pilot")]
    internal class Crew
    {
        [ForeignKey("Aircraft")]
        public int Aircraft_Id { get; set; }
        public string? Maj_Pilot { get; set; }
        public string? Assis_Pilot { get; set; }
        public string? Host1 { get; set; }
        public string? Host2 { get; set; }
        public Aircraft? Aircraft { get; set; } = null;
    }
}
