using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.Models
{
    [PrimaryKey("EmployeeId", "Qualification")]
    internal class Employee_Qualifications
    {
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public string? Qualification { get; set; }
        [InverseProperty(nameof(Employee.Qualifications))]
        public Employee? Employee { get; set; } = null;
    }
}
