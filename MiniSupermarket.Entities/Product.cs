using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.Entities
{
    [Table("Product")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductID { get; set; }           // PK, identity

        [Required]
        public string ProductName { get; set; }      // NOT NULL

        public decimal? Price { get; set; }          // NULL allowed
        public int? Quantity { get; set; }           // NULL allowed
        public string Description { get; set; }      // NULL allowed
        public string Unit { get; set; }             // NULL allowed
        public string Barcode { get; set; }          // NULL allowed

        public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
    }
}

