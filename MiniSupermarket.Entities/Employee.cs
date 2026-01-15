using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.Entities
{
    [Table("Employee")]
    public class Employee
    {
        public int EmployeeID { get; set; }          // PK, identity
        public string EmployeeName { get; set; }     // NOT NULL
        public string Phone { get; set; }            // NULL allowed
        public string Position { get; set; }         // NULL allowed
    }
}



