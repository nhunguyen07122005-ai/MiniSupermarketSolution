using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.Entities
{
    [Table("Invoice")]
    public class Invoice
    {
        public int InvoiceID { get; set; }           // PK, identity
        public DateTime? InvoiceDate { get; set; }   // NULL allowed
        public int EmployeeID { get; set; }          // FK tới Employee
        public string CustomerName { get; set; }     // NOT NULL
        public decimal? TotalAmount { get; set; }    // NULL allowed

        public Employee Employee { get; set; }       // navigation
        public ICollection<InvoiceDetail> Details { get; set; }
    }
}



